using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorioRCon.RCons
{
    internal class Constants
    {
        /// <summary>
        /// No-op command to send to the server.  Should be easily identifiable!
        /// </summary>
        internal const string CHECK_STR = "//OSW";

        /// <summary>
        /// The maximum size of an RCON packet.
        /// </summary>
        internal const int MAX_PACKET_SIZE = 4096;
    }
}
