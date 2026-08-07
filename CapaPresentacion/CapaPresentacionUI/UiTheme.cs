using System.Drawing;

namespace CapaPresentacionUI
{
    /// <summary>
    /// Paleta visual — "Blueberry Meadow" · Soft Gray-Blue Wellness 2026
    /// Warm White · Muted Blueberry · Soft Gray-Blue · Sage-Blue · Soft Periwinkle
    /// </summary>
    internal static class UiTheme
    {
        private static Color FromHtml(string html) => ColorTranslator.FromHtml(html);

        // ── Tipografía ─────────────────────────────────────────────────────────
        // Una sola familia. El peso se define con FontStyle.Bold en el sitio de uso.
        // new Font(UiTheme.FontFamily, 10F, FontStyle.Bold)  →  equivale al antiguo FontFamilySemibold
        public const string FontFamily = "Segoe UI";

        // ── Paleta principal ───────────────────────────────────────────────────
        public static readonly Color MutedBlueberry    = Color.FromArgb(138, 158, 183); // #8A9EB7
        public static readonly Color BlueberryHover    = Color.FromArgb(122, 142, 167); // #7A8EA7
        public static readonly Color SoftGrayBlue      = Color.FromArgb(185, 198, 217); // #B9C6D9
        public static readonly Color SoftGrayBlueHover = Color.FromArgb(169, 182, 201); // #A9B6C9
        public static readonly Color SageBlue          = Color.FromArgb(161, 185, 176); // #A1B9B0
        public static readonly Color SageBlueHover     = Color.FromArgb(145, 169, 160); // #91A9A0
        public static readonly Color SoftPeriwinkle    = Color.FromArgb(201, 192, 224); // #C9C0E0
        public static readonly Color PeriwinkleHover   = Color.FromArgb(185, 176, 208); // #B9B0D0
        public static readonly Color CoolCream         = Color.FromArgb(240, 236, 228); // #F0ECE4

        // ── Superficie ─────────────────────────────────────────────────────────
        public static readonly Color PageBackground  = Color.FromArgb(255, 253, 249); // #FFFDF9
        public static readonly Color CardBackground  = Color.FromArgb(246, 245, 242); // #F6F5F2
        public static readonly Color CardWhite       = Color.White;
        public static readonly Color InputFill       = Color.FromArgb(251, 250, 247); // #FBFAF7
        public static readonly Color BorderLight     = Color.FromArgb(228, 225, 218); // #E4E1DA
        public static readonly Color TextPrimary     = Color.FromArgb(38, 49, 63);    // #26313F
        public static readonly Color TextSecondary   = Color.FromArgb(90, 99, 117);   // #5A6375
        public static readonly Color TextInactive    = Color.FromArgb(184, 185, 194); // #B8B9C2

        // ── Pill toggle (pnlEstado radio group) ───────────────────────────────
        // Fondo del contenedor pill que agrupa los botones Todos / Activos / Inactivos
        public static readonly Color PillBackground  = Color.FromArgb(245, 240, 242); // #F5F0F2

        // ── Alerta — Bajo stock / Por vencer ──────────────────────────────────
        public static readonly Color AmberWarningBg   = Color.FromArgb(255, 248, 235); // #FFF8EB
        public static readonly Color AmberWarningText = Color.FromArgb(160, 100,  40); // #A06428

        // ── Hint de vencimiento (DateTimePicker label secundario) ─────────────
        public static readonly Color VencimientoHintFore = Color.FromArgb(170, 153, 145); // #AA9991

        // ── Legado / compat ────────────────────────────────────────────────────
        public static readonly Color GhostWhite      = PageBackground;
        public static readonly Color Strawberry      = MutedBlueberry;
        public static readonly Color StrawberryHover = BlueberryHover;
        public static readonly Color MatchaFloat     = SageBlue;
        public static readonly Color MatchaText      = Color.FromArgb(57, 102, 94);
        public static readonly Color Tangerine       = SoftGrayBlue;
        public static readonly Color TangerineText   = Color.FromArgb(100, 115, 140);
        public static readonly Color MistySteel      = TextInactive;
        public static readonly Color MistySteelText  = TextSecondary;
        public static readonly Color AliceBlue       = BorderLight;

        // ── Grilla ─────────────────────────────────────────────────────────────
        public static readonly Color TableHeaderBack       = Color.White;
        public static readonly Color TableHeaderFore       = Color.FromArgb(90, 99, 117);
        public static readonly Color GridLine              = Color.FromArgb(228, 225, 218);
        public static readonly Color RowBackground         = Color.White;
        public static readonly Color RowInactiveBackground = Color.FromArgb(250, 249, 246);
        public static readonly Color RowInactiveFore       = TextInactive;
        public static readonly Color SelectionBack         = Color.FromArgb(232, 237, 248);
        public static readonly Color SelectionFore         = TextPrimary;

        // ── Botón primario ─────────────────────────────────────────────────────
        public static readonly Color AccentPrimary      = MutedBlueberry;
        public static readonly Color AccentPrimaryHover = BlueberryHover;
        public static readonly Color AccentPrimaryText  = Color.White;

        // ── Legado AccentPurple → BlueberryMeadow ─────────────────────────────
        public static readonly Color AccentPurple      = MutedBlueberry;
        public static readonly Color AccentPurpleHover = BlueberryHover;
        public static readonly Color AccentPurpleLight = Color.FromArgb(232, 237, 248); // #E8EDF8

        // ── Badges ─────────────────────────────────────────────────────────────
        public static readonly Color BadgeActiveBg       = FromHtml("#DCFCE7");
        public static readonly Color BadgeActiveDot      = FromHtml("#16A34A");
        public static readonly Color BadgeActiveText     = FromHtml("#166534");
        public static readonly Color BadgeInactiveBg     = FromHtml("#F1F5F9");
        public static readonly Color BadgeInactiveDot    = FromHtml("#94A3B8");
        public static readonly Color BadgeInactiveText   = FromHtml("#64748B");
        public static readonly Color BadgeConfirmedBg    = FromHtml("#DBEAFE");
        public static readonly Color BadgeConfirmedDot   = FromHtml("#2563EB");
        public static readonly Color BadgeConfirmedText  = FromHtml("#1D4ED8");
        public static readonly Color BadgePendingBg      = FromHtml("#FEF9C3");
        public static readonly Color BadgePendingDot     = FromHtml("#CA8A04");
        public static readonly Color BadgePendingText    = FromHtml("#854D0E");
        public static readonly Color BadgeInProgressBg   = FromHtml("#EDE9FE");
        public static readonly Color BadgeInProgressDot  = FromHtml("#7C3AED");
        public static readonly Color BadgeInProgressText = FromHtml("#5B21B6");
        public static readonly Color BadgeCanceledBg     = FromHtml("#FEE2E2");
        public static readonly Color BadgeCanceledDot    = FromHtml("#DC2626");
        public static readonly Color BadgeCanceledText   = FromHtml("#991B1B");

        // Alergias por severidad
        public static readonly Color BadgeAllergyMildBg       = FromHtml("#FFF4EF");
        public static readonly Color BadgeAllergyMildText     = FromHtml("#7C2D12");
        public static readonly Color BadgeAllergyModerateBg   = FromHtml("#FFEDD5");
        public static readonly Color BadgeAllergyModerateText = FromHtml("#9A3412");
        public static readonly Color BadgeAllergySevereBg     = FromHtml("#FEE2E2");
        public static readonly Color BadgeAllergySevereText   = FromHtml("#991B1B");

        public static readonly Color BadgePurpleBg   = BadgeInProgressBg;
        public static readonly Color BadgePurpleText = BadgeInProgressText;
        public static readonly Color BadgeGreenBg    = BadgeActiveBg;
        public static readonly Color BadgeGreenText  = BadgeActiveText;
        public static readonly Color BadgeYellowBg   = BadgePendingBg;
        public static readonly Color BadgeYellowText = BadgePendingText;
        public static readonly Color BadgeRedBg      = BadgeCanceledBg;
        public static readonly Color BadgeRedText    = BadgeCanceledText;

        // ── Estado activo ──────────────────────────────────────────────────────
        public static readonly Color StatusActiveBack = BadgeGreenBg;
        public static readonly Color StatusActiveFore = BadgeGreenText;

        // ── Estados de citas ───────────────────────────────────────────────────
        public static readonly Color StatusPendiente  = BadgePendingDot;
        public static readonly Color StatusConfirmado = BadgeConfirmedDot;
        public static readonly Color StatusEnCurso    = BadgeInProgressDot;
        public static readonly Color StatusCompletado = BadgeActiveDot;
        public static readonly Color StatusCancelado  = BadgeCanceledDot;

        // ── Saldo ──────────────────────────────────────────────────────────────
        public static readonly Color SaldoAlDia     = SageBlue;
        public static readonly Color SaldoPendiente = Color.FromArgb(138, 158, 183);

        // ── Tabs ───────────────────────────────────────────────────────────────
        public static readonly Color TabIndicator    = Color.FromArgb(246, 174, 192); // Rosa
        public static readonly Color TabInactiveText = TextInactive;
        public static readonly Color TabActiveText   = Color.FromArgb(200, 100, 120); // Rosa oscuro

        // ── Botones misc ───────────────────────────────────────────────────────
        public static readonly Color BtnPrimaryBg      = FromHtml("#1E293B");
        public static readonly Color BtnPrimaryFore    = Color.White;
        public static readonly Color BtnPrimaryBorder  = FromHtml("#1E293B");
        public static readonly Color BtnSuccessBg      = FromHtml("#DCFCE7");
        public static readonly Color BtnSuccessFore    = FromHtml("#166534");
        public static readonly Color BtnSuccessBorder  = FromHtml("#BBF7D0");
        public static readonly Color BtnDangerBg       = FromHtml("#FEE2E2");
        public static readonly Color BtnDangerFore     = FromHtml("#991B1B");
        public static readonly Color BtnDangerBorder   = FromHtml("#FECACA");
        public static readonly Color BtnNeutralBg      = FromHtml("#F1F5F9");
        public static readonly Color BtnNeutralFore    = FromHtml("#334155");
        public static readonly Color BtnNeutralBorder  = FromHtml("#E2E8F0");
        public static readonly Color BtnGhostBg        = Color.Transparent;
        public static readonly Color BtnGhostFore      = FromHtml("#64748B");
        public static readonly Color BtnGhostBorder    = FromHtml("#E2E8F0");
        public static readonly Color BtnInfoBg         = FromHtml("#DBEAFE");
        public static readonly Color BtnInfoFore       = FromHtml("#1D4ED8");
        public static readonly Color BtnInfoBorder     = FromHtml("#BFDBFE");
        public static readonly Color BtnWarningBg      = FromHtml("#FEF9C3");
        public static readonly Color BtnWarningFore    = FromHtml("#854D0E");
        public static readonly Color BtnWarningBorder  = FromHtml("#FDE047");
        public static readonly Color BtnDangerOutlineFore = FromHtml("#DC2626");

        // Chips/filtros reutilizables. Inactivo = borde/texto; activo = fondo solido.
        public static readonly Color ChipGreenActive   = FromHtml("#79BA85");
        public static readonly Color ChipGreenBorder   = FromHtml("#D2EAD6");
        public static readonly Color ChipGreenHover    = FromHtml("#D1DFD2");
        public static readonly Color ChipRedActive     = FromHtml("#C26464");
        public static readonly Color ChipRedBorder     = FromHtml("#F5BDBD");
        public static readonly Color ChipRedHover      = FromHtml("#FFE2E1");
        public static readonly Color ChipPurpleActive  = FromHtml("#B5ABDD");
        public static readonly Color ChipPurpleBorder  = FromHtml("#E4D3EE");
        public static readonly Color ChipPurpleHover   = FromHtml("#EFE6FF");
        public static readonly Color ChipYellowActive  = FromHtml("#F4D29E");
        public static readonly Color ChipYellowBorder  = FromHtml("#FFBE82");
        public static readonly Color ChipYellowHover   = FromHtml("#EDE9D5");
        public static readonly Color ChipBlackActive   = FromHtml("#1A1A2E");
        public static readonly Color ChipBlackBorder   = FromHtml("#1A1A2E");
        public static readonly Color ChipBlackHover    = Color.FromArgb(24, 26, 26, 46);

        public static readonly Color ButtonPrimary       = BtnPrimaryBg;
        public static readonly Color ButtonPrimaryText   = BtnPrimaryFore;
        public static readonly Color ButtonOutlineFill   = BtnGhostBg;
        public static readonly Color ButtonOutlineBorder = BtnGhostBorder;
        public static readonly Color ButtonSecondaryBg   = BtnNeutralBg;
        public static readonly Color ButtonSecondaryFg   = BtnNeutralFore;
        public static readonly Color ButtonDangerBg      = BtnDangerBg;
        public static readonly Color ButtonDangerFg      = BtnDangerFore;

        // ── Miscelánea ─────────────────────────────────────────────────────────
        public static readonly Color FocusBorder    = BtnPrimaryBg;
        public static readonly Color CheckboxAccent = BtnPrimaryBg;
        public static readonly Color CheckboxNeutral = TextInactive;
        public static readonly Color AccentGreen    = SageBlue;

        // ── Fuentes preconfiguradas ───────────────────────────────────────────
        // Cada llamada devuelve una instancia nueva — WinForms hace Dispose por control.
        // Tamaños y pesos estandarizados para todo el sistema.
        public static Font TitleFont()      => new Font(FontFamily, 17F, FontStyle.Bold);   // títulos de modal
        public static Font HeadingFont()    => new Font(FontFamily, 14F, FontStyle.Bold);   // headings de sección
        public static Font SubheadingFont() => new Font(FontFamily, 11F, FontStyle.Bold);   // subheadings (tags titulo)
        public static Font LabelFont()      => new Font(FontFamily, 9F, FontStyle.Bold);    // labels de campo
        public static Font BodyFont()       => new Font(FontFamily, 10F);                   // texto de input
        public static Font SmallFont()      => new Font(FontFamily, 8.5F);                  // hints, contadores
        public static Font ButtonFont()     => new Font(FontFamily, 10F, FontStyle.Bold);   // botones primarios/outline
        public static Font ChipFont()       => new Font(FontFamily, 9F);                    // chips/badges/toggles
        public static Font ChipBoldFont()   => new Font(FontFamily, 9F, FontStyle.Bold);    // chips destacados

        // ── Colores de estado en barra (frmAgenda — tarjetas de reservas) ────
        public static readonly Color StatusPendienteBar  = Color.FromArgb(245, 124,   0);   // naranja
        public static readonly Color StatusEnCursoBar    = Color.FromArgb( 94,  53, 177);   // púrpura
        public static readonly Color StatusCompletadoBar = Color.FromArgb( 46, 125,  50);   // verde
        public static readonly Color StatusConfirmadoBar = Color.FromArgb( 30, 136, 229);   // azul
        public static readonly Color StatusCanceladoBar  = Color.FromArgb(216,  27,  96);   // rosa fuerte

        // ── Alerta warning (alergias en carrito) ─────────────────────────────
        public static readonly Color AlertWarningBg   = Color.FromArgb(254, 243, 199); // #FEF3C7
        public static readonly Color AlertWarningFore = Color.FromArgb(146,  64,  14); // #92400E
        public static readonly Color AlertWarningBorder = Color.FromArgb(252, 211,  77); // #FCD34D

        // ── Deuda (carrito y badges de cliente) ──────────────────────────────
        public static readonly Color DeudaBg   = Color.FromArgb(255, 247, 237); // #FFF7ED
        public static readonly Color DeudaFore = Color.FromArgb(180,  80,   0); // #B45000

        // ── Negro estandarizado para botones primarios negros ────────────────
        public static readonly Color BlackButtonBg    = Color.FromArgb(38, 49, 63);  // #26313F (igual TextPrimary)
        public static readonly Color BlackButtonHover = Color.FromArgb(20, 28, 40);  // #141C28
    }
}
