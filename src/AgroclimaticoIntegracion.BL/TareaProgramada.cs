using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
//using System.Threading.Tasks;
using Microsoft.Win32.TaskScheduler;
//using ASquare.WindowsTaskScheduler;
namespace Inguz.BL.AgroclimaticoIntegracion
{
    public class TareaProgramada
    {
        /*
         * crear app win para que sea ejecutada por la tarea programada
         */
        public static void programar(double frecuenciaHoras, DateTime fecInicioEjecucion)
        {
            // Get the service on the local machine
            using (TaskService ts = new TaskService())//"192.168.0.103" ,"Pedro Huaiquilaf", "PedroHuaiquilaf", "dahianna"))
            {
                // Create a new task definition and assign properties
                TaskDefinition td = ts.NewTask();
                td.RegistrationInfo.Description = System.Configuration.ConfigurationManager.AppSettings.Get("Inguz.Bl.Agroclimatico.TareaProgramada.Descripcion");
                td.Principal.LogonType = TaskLogonType.InteractiveToken;

                // Add a trigger that will fire the task at this time every other day
                DailyTrigger dt = (DailyTrigger)td.Triggers.Add(new DailyTrigger(1));
                dt.StartBoundary = fecInicioEjecucion;//Hora inicio ejecución editable por el usuario
                dt.Repetition.Duration = TimeSpan.Zero;//Indefinido NO EDITABLE
                dt.Repetition.Interval = TimeSpan.FromHours(frecuenciaHoras);//Podría ser editable

                // Add an action that will launch Notepad whenever the trigger fires
                td.Actions.Add(new ExecAction(System.Configuration.ConfigurationManager.AppSettings.Get("Inguz.Bl.Agroclimatico.TareaProgramada.AppEjecutar")));

                // Register the task in the root folder
                string taskName = System.Configuration.ConfigurationManager.AppSettings.Get("Inguz.Bl.Agroclimatico.TareaProgramada.Nombre");
                ts.RootFolder.RegisterTaskDefinition(taskName, td);
            }
            //        var response = WindowTaskScheduler
            //.Configure()
            //.CreateTask("TaskName", System.Configuration.ConfigurationManager.AppSettings.Get("Inguz.Bl.Agroclimatico.TareaProgramada.Ejecutar"))
            //.RunDaily()
            //.RunEveryXMinutes(10)
            //.RunDurationFor(new TimeSpan(18, 0, 0))
            //.SetStartDate(new DateTime(2015, 8, 8))
            //.SetStartTime(new TimeSpan(8, 0, 0))
            //.Execute();
        }
            
    }
}
