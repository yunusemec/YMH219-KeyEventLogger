namespace KeyEventLogger.Modeller;

/// <summary>Kaydedilen klavye olayinin turunu belirtir.</summary>
public enum OlayTuru
{
    /// <summary>Tusa basildi (KeyDown).</summary>
    TusaBasildi,

    /// <summary>Tus birakildi (KeyUp).</summary>
    TusBirakildi,

    /// <summary>Karakter uretildi (KeyPress).</summary>
    KarakterUretildi
}
