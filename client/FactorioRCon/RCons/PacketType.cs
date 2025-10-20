using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorioRCon.RCons
{
    public enum PacketType
    {
        // SERVERDATA_RESPONSE_VALUE
        Response = 0,

        // SERVERDATA_AUTH_RESPONSE
        AuthResponse = 2,

        // SERVERDATA_EXECCOMMAND
        ExecCommand = 2,

        // SERVERDATA_AUTH
        Auth = 3
    }
}
