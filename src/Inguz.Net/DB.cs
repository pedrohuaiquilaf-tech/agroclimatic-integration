using System;
using System.Collections.Generic;
using System.Text;
using System.Data;
/*Oracle.ini*/
//using Oracle.DataAccess.Client;
//using Oracle.DataAccess.Types;
/*Oracle.fin*/
using System.Data.SqlClient;
using System.Data.SQLite;
using MySql.Data.MySqlClient;

namespace Inguz.Net
{
    public class DB
    {
        private static string connString;
        private string baseDatos;
        public DB()

        {
            connString = System.Configuration.ConfigurationManager.AppSettings.Get("CONNECTIONSTRING");
            baseDatos = System.Configuration.ConfigurationManager.AppSettings.Get("BBDD");
        }
        public DB(string _connString, string _baseDatos)
        {
            connString = _connString;
            baseDatos = _baseDatos;
        }
        public bool abrirConexion()
        {
            switch (baseDatos)
            {
                case "SQLSERVER":
                    if (SQLServer.abrirConexion())
                        return true;
                    break;
                case "SQLITE":
                    if (SQLITE.abrirConexion())
                        return true;
                    break;
                case "MYSQL":
                    if (MYSQL.abrirConexion())
                        return true;
                    break;
                default:
                    throw new System.Exception("Tipo de Base de Datos no informada o inválida. Tipos aceptados: SQLSERVER, SQLITE, MYSQL");
                    //case "ORACLE":
                    //    if (Oracle.abrirConexion())
                    //        return true;
                    //    break;
            }
            return false;
          }
        public void cerrarConexion()
        {
            switch (baseDatos)
            {
                case "SQLSERVER":
                    SQLServer.cerrarConexion();
                    break;
                case "SQLITE":
                    SQLITE.cerrarConexion();
                    break;
                case "MYSQL":
                    MYSQL.cerrarConexion();
                    break;
                    //case "ORACLE":
                    //    Oracle.cerrarConexion();
                    //    break;
            }
        }
        public void iniciarTransaccion()
        {
            switch (baseDatos)
            {
                case "SQLSERVER":
                    SQLServer.iniciarTransaccion();
                    break;
                case "SQLITE":
                    SQLITE.iniciarTransaccion();
                    break;
                case "MYSQL":
                    MYSQL.iniciarTransaccion();
                    break;
                    //case "ORACLE":
                    //    Oracle.iniciarTransaccion();
                    //    break;
            }
        }
        /*Sólo SQL SERVER*/
        public void ejecutarQuery(string nombreSP, string[] nombreParametros, string[] tipoParametros, string[] direccionParametros, object[] valores)
        {
            switch (baseDatos)
            {
                case "SQLSERVER":
                    SQLServer.ejecutarQuery(nombreSP, nombreParametros, tipoParametros, direccionParametros, valores);
                    break;
                case "SQLITE":
                    throw new Inguz.Net.Exception(1, "No existe esta opción para SQLITE");
                case "MYSQL":
                    throw new Inguz.Net.Exception(1, "No existe esta opción para MYSQL");
                    //break;
            }
        }
        public void ejecutarQuery(string strSelect)
        {
            switch (baseDatos)
            {
                case "SQLSERVER":
                    SQLServer.ejecutarQuery(strSelect);
                    break;
                case "SQLITE":
                    SQLITE.ejecutarQuery(strSelect);
                    break;
                case "MYSQL":
                    MYSQL.ejecutarQuery(strSelect);
                    break;
            }
        }
        public DataSet ejecutarQueryDS(string nombreSP, string[] nombreParametros, string[] tipoParametros, string[] direccionParametros, object[] valores)
        {
            DataSet ds = new DataSet();
            switch (baseDatos)
            {
                case "SQLSERVER":
                    ds=SQLServer.ejecutarQueryDS(nombreSP, nombreParametros, tipoParametros, direccionParametros, valores);
                    break;
                case "SQLITE":
                    throw new Inguz.Net.Exception(1, "No existe esta opción para SQLITE");
                case "MYSQL":
                    throw new Inguz.Net.Exception(1, "No existe esta opción para MYSQL");
                    //case "ORACLE":
                    //    ds=Oracle.ejecutarQueryDS(nombreSP, nombreParametros, tipoParametros, direccionParametros, valores);
                    //    break;
            }
            return ds;
        }
        public DataSet ejecutarQueryDS(string strSelect)
        {
            DataSet ds = new DataSet();
            switch (baseDatos)
            {
                case "SQLSERVER":
                    ds = SQLServer.ejecutarQueryDS(strSelect);
                    break;
                case "SQLITE":
                    ds = SQLITE.ejecutarQueryDS(strSelect);
                    break;
                case "MYSQL":
                    ds = MYSQL.ejecutarQueryDS(strSelect);
                    break;
            }
            return ds;
        }
        
        public void cancelarTransaccion()
        {
            switch (baseDatos)
            {
                case "SQLSERVER":
                    SQLServer.cancelarTransaccion();
                    break;
                case "SQLITE":
                    SQLITE.cancelarTransaccion();
                    break;
                case "MYSQL":
                    MYSQL.cancelarTransaccion();
                    break;
                    //case "ORACLE":
                    //    Oracle.cancelarTransaccion();
                    //    break;
            }
        }
        public void confirmarTransaccion()
        {
            switch (baseDatos)
            {
                case "SQLSERVER":
                    SQLServer.confirmarTransaccion();
                    break;
                case "SQLITE":
                    SQLITE.confirmarTransaccion();
                    break;
                case "MYSQL":
                    MYSQL.confirmarTransaccion();
                    break;
                    //case "ORACLE":
                    //    Oracle.confirmarTransaccion();
                    //    break;
            }
        }
        private class SQLServer
        {
            
            private static SqlConnection conn;
            private static SqlTransaction transaction = null;
            private static SqlCommand comando;
            public static bool abrirConexion()
            {
                conn = new SqlConnection(connString);
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    conn.Open();
                }
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    return true;
                }
                return false;
            }
            public static void cerrarConexion()
            {
                if (conn.State != System.Data.ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
            public static void iniciarTransaccion()
            {
                if (conn != null)
                transaction = conn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            }
            
            public static void confirmarTransaccion()
            {
                if (transaction != null)
                    transaction.Commit();

            }
            public static void cancelarTransaccion()
            {
                if (transaction != null)
                    transaction.Rollback();
            }
            private static void crearComando(string nombrePackage, string[] nombreParametros, string[] tipoParametros, object[] valores, string[] direccionParametros)
            {
                comando = conn.CreateCommand();
                comando.CommandType = System.Data.CommandType.StoredProcedure;
                comando.CommandText = nombrePackage;
                if (transaction != null)
                    comando.Transaction = transaction;
                int i = 0;
                for (i = 0; i < nombreParametros.Length; i++)
                {
                    SqlParameter par = new SqlParameter();
                    par.ParameterName = nombreParametros[i].ToString();

                    switch (tipoParametros[i].ToString())
                    {
                        case "int":
                            par.SqlDbType = SqlDbType.Decimal;
                            if (!(valores == null))
                            {
                                if ((valores[i] == null || valores[i] == DBNull.Value))
                                {
                                    par.Value = DBNull.Value;
                                }
                                else
                                {
                                    par.Value = Decimal.Parse(valores[i].ToString());
                                }
                            }
                            else
                            {
                                par.Value = DBNull.Value;
                            }
                            break;
                        case "string":
                            par.SqlDbType = SqlDbType.NVarChar;
                            if ((valores[i] == null || valores[i] == DBNull.Value))
                            {
                                par.Value = DBNull.Value;
                            }
                            else
                            {
                                par.Value = valores[i].ToString();
                            }
                            break;
                        case "date":
                            par.SqlDbType = SqlDbType.DateTime;
                            if (valores[i] == null || valores[i]== DBNull.Value)
                            {
                                par.Value = DBNull.Value;
                            }
                            else
                            {
                                par.Value = Convert.ToDateTime(valores[i]);
                            }
                            break;
                        /*case "cursor":
                            par.SqlDbType = SqlDbType.c
                            break;*/
                        case "blob":
                            par.SqlDbType = SqlDbType.Image;
                            if ((valores[i] == null || valores[i] == DBNull.Value))
                            {
                                par.Value = DBNull.Value;
                            }
                            else
                            {
                                par.Value = valores[i];
                            }
                            break;
                    }
                    switch (direccionParametros[i].ToString())
                    {
                        case "in":
                            par.Direction = System.Data.ParameterDirection.Input;
                            break;
                        case "out":
                            par.Direction = System.Data.ParameterDirection.Output;
                            break;
                    }
                    comando.Parameters.Add(par);
                }
            }
            private static void crearComando(string strSelect)
            {
                comando = conn.CreateCommand();
                comando.CommandType = System.Data.CommandType.Text;
                comando.CommandText = strSelect;
                if (transaction != null)
                    comando.Transaction = transaction;
                
            }
            public static DataSet ejecutarQueryDS(string nombreSP, string[] nombreParametros, string[] tipoParametros, string[] direccionParametros, object[] valores)
            {
                string nombreCursor = String.Empty;
                DataSet ds = new DataSet();
                crearComando(nombreSP, nombreParametros, tipoParametros, valores, direccionParametros);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = comando;
                adapter.Fill(ds);
               
                return ds;
            }
            public static DataSet ejecutarQueryDS(string strSelect)
            {
                string nombreCursor = String.Empty;
                DataSet ds = new DataSet();
                crearComando(strSelect);
                SqlDataAdapter adapter = new SqlDataAdapter();
                adapter.SelectCommand = comando;
                adapter.Fill(ds);

                return ds;
            }
            public static void ejecutarQuery(string nombreSP, string[] nombreParametros, string[] tipoParametros, string[] direccionParametros, object[] valores)
            {
                crearComando(nombreSP, nombreParametros, tipoParametros, valores, direccionParametros);

                comando.ExecuteNonQuery();
                
            }
            public static void ejecutarQuery(string strSelect)
            {
                crearComando(strSelect);

                comando.ExecuteNonQuery();

            }
            
            //private static bool devuelveCursor(OracleCommand comando, ref string nombreCursor)
            //{
            //    bool res = false;
            //    nombreCursor = String.Empty;
            //    int i = 0;
            //    foreach (OracleParameter p in comando.Parameters )
            //    {
            //        if (p.OracleDbType == OracleDbType.RefCursor)
            //        {
            //            nombreCursor = p.ParameterName;
            //            res = true;
            //        }
            //    }

            //    return res;
            //}
        }
        private class SQLITE
        {

            private static SQLiteConnection conn;
            private static SQLiteTransaction transaction = null;
            private static SQLiteCommand comando;
            public static bool abrirConexion()
            {
                conn = new SQLiteConnection(connString);
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    conn.Open();
                }
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    return true;
                }
                return false;
            }
            public static void cerrarConexion()
            {
                if (conn.State != System.Data.ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
            public static void iniciarTransaccion()
            {
                if (conn != null)
                    transaction = conn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            }

            public static void confirmarTransaccion()
            {
                if (transaction != null)
                    transaction.Commit();

            }
            public static void cancelarTransaccion()
            {
                if (transaction != null)
                    transaction.Rollback();
            }
            private static void crearComando(string strSelect)
            {
                comando = conn.CreateCommand();
                comando.CommandType = System.Data.CommandType.Text;
                comando.CommandText = strSelect;
                if (transaction != null)
                    comando.Transaction = transaction;

            }
            public static DataSet ejecutarQueryDS(string strSelect)
            {
                string nombreCursor = String.Empty;
                DataSet ds = new DataSet();
                crearComando(strSelect);
                SQLiteDataAdapter adapter = new SQLiteDataAdapter();
                adapter.SelectCommand = comando;
                adapter.Fill(ds);

                return ds;
            }
            public static void ejecutarQuery(string strSelect)
            {
                crearComando(strSelect);

                comando.ExecuteNonQuery();
            }
        }
        private class MYSQL
        {

            private static MySqlConnection conn;
            private static MySqlTransaction transaction = null;
            private static MySqlCommand comando;
            public static bool abrirConexion()
            {
                conn = new MySqlConnection(connString);
                if (conn.State != System.Data.ConnectionState.Open)
                {
                    conn.Open();
                }
                if (conn.State == System.Data.ConnectionState.Open)
                {
                    return true;
                }
                return false;
            }
            public static void cerrarConexion()
            {
                if (conn.State != System.Data.ConnectionState.Closed)
                {
                    conn.Close();
                }
            }
            public static void iniciarTransaccion()
            {
                if (conn != null)
                    transaction = conn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
            }

            public static void confirmarTransaccion()
            {
                if (transaction != null)
                    transaction.Commit();

            }
            public static void cancelarTransaccion()
            {
                if (transaction != null)
                    transaction.Rollback();
            }
            private static void crearComando(string strSelect)
            {
                comando = conn.CreateCommand();
                comando.CommandType = System.Data.CommandType.Text;
                comando.CommandText = strSelect;
                if (transaction != null)
                    comando.Transaction = transaction;

            }
            public static DataSet ejecutarQueryDS(string strSelect)
            {
                string nombreCursor = String.Empty;
                DataSet ds = new DataSet();
                crearComando(strSelect);
                MySqlDataAdapter adapter = new MySqlDataAdapter();
                adapter.SelectCommand = comando;
                adapter.Fill(ds);
                //using (var adapter = new MySqlDataAdapter(comando))
                //{
                //    adapter.Fill(ds);
                //}

                return ds;
            }
            public static void ejecutarQuery(string strSelect)
            {
                crearComando(strSelect);

                comando.ExecuteNonQuery();
            }
        }
        //private class Oracle
        //{
        //    //static string connString;
        //    private static OracleConnection conn;
        //    private static OracleTransaction transaction = null;
        //    private static OracleCommand comando;
        //    public static bool abrirConexion()
        //    {
        //        conn = new OracleConnection(connString);
        //        if (conn.State != System.Data.ConnectionState.Open)
        //        {
        //            conn.Open();
        //        }
        //        if (conn.State == System.Data.ConnectionState.Open)
        //        {
        //            return true;
        //        }
        //        return false;
        //    }
        //    public static void cerrarConexion()
        //    {
        //        if (conn.State != System.Data.ConnectionState.Closed)
        //        {
        //            conn.Close();
        //        }
        //    }
        //    public static void iniciarTransaccion()
        //    {
        //        if (conn != null)
        //            transaction = conn.BeginTransaction(System.Data.IsolationLevel.ReadCommitted);
        //    }
        //    public static void confirmarTransaccion()
        //    {
        //        if (transaction != null)
        //            transaction.Commit();

        //    }
        //    public static void cancelarTransaccion()
        //    {
        //        if (transaction != null)
        //            transaction.Rollback();
        //    }
        //    private static void crearComando(string nombrePackage, string[] nombreParametros, string[] tipoParametros, object[] valores, string[] direccionParametros)
        //    {
        //        comando = conn.CreateCommand();
        //        comando.CommandType = System.Data.CommandType.StoredProcedure;
        //        comando.CommandText = nombrePackage;

        //        int i = 0;
        //        for (i = 0; i < nombreParametros.Length; i++)
        //        {
        //            OracleParameter par = new OracleParameter();
        //            par.ParameterName = nombreParametros[i].ToString();

        //            switch (tipoParametros[i].ToString())
        //            {
        //                case "int":
        //                    par.OracleDbType = OracleDbType.Long;
        //                    if (!(valores == null))
        //                    {
        //                        if ((valores[i] == null))
        //                        {
        //                            par.Value = DBNull.Value;
        //                        }
        //                        else
        //                        {
        //                            par.Value = Decimal.Parse(valores[i].ToString());
        //                        }
        //                    }
        //                    else
        //                    {
        //                        par.Value = DBNull.Value;
        //                    }
        //                    break;
        //                case "string":
        //                    par.OracleDbType = OracleDbType.Varchar2;
        //                    if ((valores[i] == null))
        //                    {
        //                        par.Value = DBNull.Value;
        //                    }
        //                    else
        //                    {
        //                        par.Value = valores[i].ToString();
        //                    }
        //                    break;
        //                case "date":
        //                    par.OracleDbType = OracleDbType.Date;
        //                    if ((valores[i] == null))
        //                    {
        //                        par.Value = DBNull.Value;
        //                    }
        //                    else
        //                    {
        //                        par.Value = Convert.ToDateTime(valores[i]);
        //                    }
        //                    break;
        //                case "cursor":
        //                    par.OracleDbType = OracleDbType.RefCursor;
        //                    break;
        //                case "blob":
        //                    par.OracleDbType = OracleDbType.Blob;
        //                    if ((valores[i] == null))
        //                    {
        //                        par.Value = DBNull.Value;
        //                    }
        //                    else
        //                    {
        //                        par.Value = valores[i];
        //                    }
        //                    break;
        //            }
        //            switch (direccionParametros[i].ToString())
        //            {
        //                case "in":
        //                    par.Direction = System.Data.ParameterDirection.Input;
        //                    break;
        //                case "out":
        //                    par.Direction = System.Data.ParameterDirection.Output;
        //                    break;
        //            }
        //            comando.Parameters.Add(par);
        //        }
        //    }

        //    public static DataSet ejecutarQueryDS(string nombreSP, string[] nombreParametros, string[] tipoParametros, string[] direccionParametros, object[] valores)
        //    {
        //        string nombreCursor = String.Empty;
        //        DataSet ds = new DataSet();
        //        crearComando(nombreSP, nombreParametros, tipoParametros, valores, direccionParametros);
        //        // Dim adapter As New OracleDataAdapter(comando)
        //        OracleDataAdapter adapter = new OracleDataAdapter();
        //        // Dim nameCursor As String = String.Empty
        //        // For i = 0 To comando.Parameters.Count - 1
        //        //     If comando.Parameters.Item(i).OracleDbType = OracleDbType.RefCursor Then
        //        //         nameCursor = comando.Parameters.Item(i).ParameterName
        //        //     End If
        //        // Next
        //        comando.ExecuteNonQuery();
        //        if (devuelveCursor(comando, ref nombreCursor) == true)
        //        {
        //            foreach (OracleParameter p in comando.Parameters)
        //            {
        //                if (p.ParameterName == nombreCursor)
        //                    adapter.Fill(ds, "Table", (OracleRefCursor)p.Value);
        //            }
        //        }
        //        return ds;
        //    }

        //    private static bool devuelveCursor(OracleCommand comando, ref string nombreCursor)
        //    {
        //        bool res = false;
        //        nombreCursor = String.Empty;
        //        int i = 0;
        //        foreach (OracleParameter p in comando.Parameters)
        //        {
        //            if (p.OracleDbType == OracleDbType.RefCursor)
        //            {
        //                nombreCursor = p.ParameterName;
        //                res = true;
        //            }
        //        }

        //        return res;
        //    }
        //}

    }
}
