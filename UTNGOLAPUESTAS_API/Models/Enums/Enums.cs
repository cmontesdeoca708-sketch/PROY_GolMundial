namespace ProyectoUTNGOLApi.Models.Enums
{
    public class Enums
    {
        public enum EstadoPrediccion
        {
            PENDIENTE,
            GANADA,
            PERDIDA
        }

        public enum TipoTransaccion
        {
            BONO_BIENVENIDA,
            PREDICCION,
            PREMIO,
            BONO_DIARIO
        }

        public enum TipoLimite
        {
            MONTO_MINIMO,
            MONTO_MAXIMO,
            LIMITE_DIARIO
        }

        public enum TipoAccionAuditoria
        {
            CREAR_PREDICCION,
            LIQUIDAR,
            ACREDITAR_BONO,
            APLICAR_PROMOCION
        }

    }
}
