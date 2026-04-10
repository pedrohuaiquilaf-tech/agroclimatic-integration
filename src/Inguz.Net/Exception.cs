using System;
using System.Collections.Generic;
using System.Text;

namespace Inguz.Net
{
    public class Exception : System.Exception
    {

        private int _codError;

        public Exception(int codError, string Message) :
            base(Message)
        {
            _codError = codError;
        }

        public Exception(int codError) :
            base(traerDescError(codError))
        {
            _codError = codError;
        }

        public object ErrorMessage
        {
            get
            {
                return base.Message;
            }
        }

        public int CodError
        {
            get
            {
                return _codError;
            }
        }

        private static string traerDescError(int codError)
        {
            string mensaje = string.Empty;
            switch (codError)
            {
                case 100:
                    mensaje = "No es posible abrir la conexion a la BBDD";
                    break;
                default:
                    mensaje = string.Empty;
                    break;
            }
            return mensaje;
        }
    }
}
