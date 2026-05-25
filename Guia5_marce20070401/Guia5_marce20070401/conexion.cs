using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Guia5_marce20070401
{
    internal class conexion
    {
        public string servidor, usuario, clave, db;
        public string cadena; 

        public void conec()
        {
            servidor = "DESKTOP-GLJR0B3\\SQLEXPRESS.";
            db = "BD_Avanzada";
            usuario = "sa";
            clave = "123456";
            cadena = "server=" + servidor + ";uid=" + usuario + ";pwd=" + clave + ";database=" + db;
        }
    }
}
