using FactorioRCon.Extensions;
using FactorioRCon.Parsers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Security.Authentication;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace FactorioRCon.RCons
{
    // @see https://github.com/ScottKaye/CoreRCON
    public class RCon : IDisposable
    {
        private static RCon theInstance;
        public static RCon Instance
        {
            get
            {
                if (theInstance == null)
                {
                    theInstance = new RCon();
                }
                return theInstance;
            }
        }
        private RCon() { }

        private readonly object _lock = new object();
        private Socket socket;
        private bool connected = false;
        // When generating the packet ID, use a never-been-used (for automatic packets) ID.
        private int packetId = 1;
        // Allows us to keep track of when authentication succeeds, so we can block Connect from returning until it does.
        private TaskCompletionSource<bool> authenticationTask;
        // Map of pending command references.  These are called when a command with the matching Id (key) is received.  Commands are called only once.
        private Dictionary<int, Action<string>> pendingCommands { get; } = new Dictionary<int, Action<string>>();
        private uint reconnectDelay = 30*1000;
        private IPEndPoint endpoint;

        public void Connect(IPAddress host, ushort port, string password)
        {
            ConnectAsync(host, port, password);
        }

        public async Task ConnectAsync(IPAddress host, ushort port, string password)
        {
            endpoint = new IPEndPoint(host, port);
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            await socket.ConnectAsync(endpoint);
            connected = true;

            // Set up TCP listener
            var e = new SocketAsyncEventArgs();
            e.Completed += TCPPacketReceived;
            e.SetBuffer(new byte[Constants.MAX_PACKET_SIZE], 0, Constants.MAX_PACKET_SIZE);

            // Start listening for responses
            socket.ReceiveAsync(e);

            // Wait for successful authentication
            authenticationTask = new TaskCompletionSource<bool>();
            await SendPacketAsync(new RConPacket(0, PacketType.Auth, password));
            await authenticationTask.Task;

            Task.Run(() => WatchForDisconnection(reconnectDelay)).Forget();
        }
        /// <summary>
		/// Send a command to the server, and wait for the response before proceeding.  Expect the result to be parseable into T.
		/// </summary>
		/// <typeparam name="T">Type to parse the command as.</typeparam>
		/// <param name="command">Command to send to the server.</param>
		public async Task<T> SendCommandAsync<T>(string command) where T : class, IParseable, new()
        {
            Monitor.Enter(_lock);
            var source = new TaskCompletionSource<T>();
            var instance = ParserHelpers.CreateParser<T>();

            var container = new ParserContainer
            {
                IsMatch = line => instance.IsMatch(line),
                Parse = line => instance.Parse(line),
                Callback = parsed => source.SetResult((T)parsed)
            };

            pendingCommands.Add(++packetId, container.TryCallback);
            var packet = new RConPacket(packetId, PacketType.ExecCommand, command);
            Monitor.Exit(_lock);

            await SendPacketAsync(packet);
            return await source.Task;
        }

        /// <summary>
        /// Send a command to the server, and wait for the response before proceeding.  R
        /// </summary>
        /// <param name="command">Command to send to the server.</param>
        public async Task<string> SendCommandAsync(string command)
        {
            Monitor.Enter(_lock);
            var source = new TaskCompletionSource<string>();
            pendingCommands.Add(++packetId, source.SetResult);
            var packet = new RConPacket(packetId, PacketType.ExecCommand, command);
            Monitor.Exit(_lock);

            await SendPacketAsync(packet);
            return await source.Task;
        }
        /// <summary>
		/// Send a packet to the server.
		/// </summary>
		/// <param name="packet">Packet to send, which will be serialized.</param>
		private async Task SendPacketAsync(RConPacket packet)
        {
            if (!connected) throw new InvalidOperationException("Connection is closed.");
            await socket.SendAsync(new ArraySegment<byte>(packet.ToBytes()), SocketFlags.None);
        }
        private void RCONPacketReceived(RConPacket packet)
        {
            // Call pending result and remove from map

            if (pendingCommands.ContainsKey(packet.Id))
            {
                Action<string> action = pendingCommands[packet.Id];
                action?.Invoke(packet.Body);
                pendingCommands.Remove(packet.Id);
            }
        }
        /// <summary>
		/// Event called whenever raw data is received on the TCP socket.
		/// </summary>
		private void TCPPacketReceived(object sender, SocketAsyncEventArgs e)
        {
            // Parse out the actual RCON packet
            RConPacket packet = RConPacket.FromBytes(e.Buffer);

            if (packet.Type == PacketType.AuthResponse)
            {
                // Failed auth responses return with an ID of -1
                if (packet.Id == -1)
                {
                    throw new AuthenticationException($"Authentication failed for {socket.RemoteEndPoint}.");
                }

                // Tell Connect that authentication succeeded
                authenticationTask.SetResult(true);
            }

            // Forward to handler
            RCONPacketReceived(packet);

            // Continue listening
            if (!connected) return;
            socket.ReceiveAsync(e);
        }

        internal static string Identifier = "";
        public event Action OnDisconnected;

        /// <summary>
		/// Polls the server to check if RCON is still authenticated.  Will still throw if the password was changed elsewhere.
		/// </summary>
		/// <param name="delay">Time in milliseconds to wait between polls.</param>
		private async void WatchForDisconnection(uint delay)
        {
            int checkedDelay = checked((int)delay);

            while (true)
            {
                try
                {
                    Identifier = Guid.NewGuid().ToString().Substring(0, 5);
                    await SendCommandAsync(Constants.CHECK_STR + Identifier);
                }
                catch (Exception ex)
                {
                    Dispose();
                    OnDisconnected();
                    return;
                }

                await Task.Delay(checkedDelay);
            }
        }
        public void Dispose()
        {
            socket.Shutdown(SocketShutdown.Both);
            socket.Dispose();
        }
    }
}
