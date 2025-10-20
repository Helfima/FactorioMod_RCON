using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FactorioRCon.Extensions
{
    internal static class TaskExtensions
    {
        // Trick VS into thinking this is a resolved task
        internal static void Forget(this Task task)
        {
        }
    }
}
