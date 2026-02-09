namespace LabBadinoApp.Enums
{
    public enum SampleStatus
    {
        Pending = 0,      // Ingresada / Recibida
        InProcess = 1,    // En Proceso
        Completed = 2,    // Finalizada / Resultado disponible
        Rejected = 3      // Rechazada (e.g. muestra insuficiente)
    }
}
