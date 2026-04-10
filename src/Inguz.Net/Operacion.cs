using System;
using System.Collections.Generic;
using System.Text;

namespace Inguz.Net
{
    public class Operacion
    {
        public class ResultadoOperacion
        {

            private int _codOperacion;

            private string _DescripcionOperacion;

            public ResultadoOperacion()
            {
                _codOperacion = 0;
                _DescripcionOperacion = String.Empty;
            }

            public int CodOperacion
            {
                get
                {
                    return _codOperacion;
                }
                set
                {
                    _codOperacion = value;
                }
            }

            public string DescripcionOperacion
            {
                get
                {
                    return _DescripcionOperacion;
                }
                set
                {
                    _DescripcionOperacion = value;
                }
            }
        }
    }
}
