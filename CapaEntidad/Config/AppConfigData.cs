namespace CapaEntidad.Config
{
    public class AppConfigData
    {
        public string NombreNegocio       { get; set; } = "Mi Negocio";
        public string Direccion           { get; set; } = "";
        public string Telefono            { get; set; } = "";
        public string Email               { get; set; } = "";
        public string SitioWeb            { get; set; } = "";
        public string LogoLocalPath       { get; set; } = "";
        public string Cuit                { get; set; } = "";
        public string Moneda              { get; set; } = "ARS - Peso Argentino";
        public string ZonaHoraria         { get; set; } = "Buenos Aires (UTC-3)";
        public string HoraApertura        { get; set; } = "09:00";
        public string HoraCierre          { get; set; } = "20:00";
        public int    IntervaloTurnos     { get; set; } = 30;
        public int    DiasAnticipacion    { get; set; } = 30;
        public int    HorasMinCancelacion { get; set; } = 24;
        public decimal TasaIva           { get; set; } = 21;
        public decimal DescuentoMax       { get; set; } = 30;
        public bool   PermitirAbonos      { get; set; } = true;
        public bool   RequiereCajaAbierta { get; set; } = true;
        // Si está activado, el usuario puede cerrar sesión aunque su caja siga abierta
        // (el bypass queda auditado). Default false → bloquear cierre de sesión con caja abierta.
        public bool   PermitirCerrarSesionSinCaja { get; set; } = false;

        // WhatsApp Meta Business API
        public string WhatsAppToken       { get; set; } = "";
        public string WhatsAppPhoneId     { get; set; } = "";
        public string WhatsAppBusinessId  { get; set; } = "";
        public bool   WhatsAppActivo      { get; set; } = false;

        // Transferencia bancaria — datos del salón mostrados al cobrar
        public string TransferTitular     { get; set; } = "";
        public string TransferAlias       { get; set; } = "";
        public string TransferCBU         { get; set; } = "";
        public string TransferQrPath      { get; set; } = "";
    }
}
