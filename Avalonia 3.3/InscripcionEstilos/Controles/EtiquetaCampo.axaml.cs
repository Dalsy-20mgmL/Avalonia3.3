using Avalonia.Controls;

namespace Formulario.Controles;

public partial class EtiquetaCampo : UserControl
{
    public EtiquetaCampo()
    {
        InitializeComponent();
    }

    public string Etiqueta
    {
        get => TextoEtiqueta.Text ?? "";
        set => TextoEtiqueta.Text = value;
    }

    public string TextoAyuda
    {
        get => CajaTexto.Watermark ?? "";
        set => CajaTexto.Watermark = value;
    }
}