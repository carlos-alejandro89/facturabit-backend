using System.Globalization;
using System.Xml.Linq;
using FacturaBit.Application.Abstractions;
using FacturaBit.Application.DTOs;
using FacturaBit.Application.Exceptions;
using FacturaBit.Domain.Entities;
using QRCoder;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace FacturaBit.Infrastructure.Services;

public sealed class DocumentPdfService : IDocumentPdfService
{
    private const string Green = "#07584F";
    private const string DeepGreen = "#063D38";
    private const string Gold = "#F7B733";
    private const string Ink = "#172A27";
    private const string Muted = "#65736F";
    private const string Border = "#DCE4E0";
    private const string Paper = "#F6F8F7";
    private const string SoftiOrange = "#FF7A19";
    private const string SoftiPaper = "#F4F2EF";
    private const string SoftiBorder = "#DDD9D3";
    private const string SoftiInk = "#242329";
    private readonly ISatCatalogosRepository _catalogosRepository;

    static DocumentPdfService() => QuestPDF.Settings.License = LicenseType.Community;

    public DocumentPdfService(ISatCatalogosRepository catalogosRepository)
    {
        _catalogosRepository = catalogosRepository;
    }

    public async Task<byte[]> GenerarCfdiAsync(
        string xml,
        EntidadFiscal? entidadFiscal = null,
        CancellationToken cancellationToken = default)
    {
        try
        {
            XDocument document = XDocument.Parse(xml);
            XElement root = document.Root ?? throw new FacturacionException("El XML del CFDI no contiene un comprobante.");
            XElement? emisor = Elemento(document, "Emisor");
            XElement? receptor = Elemento(document, "Receptor");
            CfdiCatalogDescriptionsDto descriptions = await _catalogosRepository.ObtenerDescripcionesCfdiAsync(
                Atributo(emisor, "RegimenFiscal"),
                Atributo(receptor, "RegimenFiscalReceptor"),
                Atributo(receptor, "UsoCFDI"),
                Atributo(root, "FormaPago"),
                Atributo(root, "MetodoPago"),
                cancellationToken);
            CfdiPrintData data = ParseCfdi(document, entidadFiscal, descriptions);
            return entidadFiscal?.PlantillaPdf?.ToLowerInvariant() switch
            {
                "clasica" => GenerarClasica(data),
                "softi" => GenerarSofti(data),
                _ => GenerarCartiVerde(data)
            };
        }
        catch (FacturacionException) { throw; }
        catch (Exception exception) { throw new FacturacionException("No fue posible generar el PDF del CFDI.", exception); }
    }

    public static byte[] GenerarCotizacion(Cotizacion cotizacion, IReadOnlyCollection<ConceptoCotizacion> conceptos)
    {
        var emisor = cotizacion.Emisor;
        var contenido = cotizacion.Contenido.RootElement;
        static string Leer(System.Text.Json.JsonElement objeto, string clave) =>
            objeto.ValueKind == System.Text.Json.JsonValueKind.Object &&
            objeto.TryGetProperty(clave, out var valor) && valor.ValueKind == System.Text.Json.JsonValueKind.String
                ? valor.GetString() ?? "" : "";
        var vigencia = Leer(contenido, "vigencia");
        var vigenciaLarga = DateOnly.TryParseExact(vigencia, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var fechaVigencia)
            ? fechaVigencia.ToString("d 'de' MMMM 'de' yyyy", CultureInfo.GetCultureInfo("es-MX"))
            : vigencia;
        var entrega = Leer(contenido, "tiempoEntrega");
        var correoCliente = contenido.TryGetProperty("receiver", out var receptor) ? Leer(receptor, "email") : "";
        var telefonos = string.Join(" / ", new[] { emisor.TelefonoComercial, emisor.TelefonoComercial2 }
            .Where(t => !string.IsNullOrWhiteSpace(t)));
        var (accent, background, border, ink, radius) = emisor.PlantillaPdf?.ToLowerInvariant() switch
        {
            "softi" => (SoftiOrange, SoftiPaper, SoftiBorder, SoftiInk, 10f),
            "clasica" => ("#202124", "#ECEDEF", "#DADCE0", "#202124", 0f),
            _ => (Green, Paper, Border, Ink, 0f)
        };
        var logo = DecodeImage(emisor.LogoBase64);
        string Money(decimal value) => value.ToString("C2", CultureInfo.GetCultureInfo("es-MX"));
        var subtotal = conceptos.Sum(c => c.Importe);
        var descuento = conceptos.Sum(c => c.Descuento);
        var iva = conceptos.Sum(c => c.Iva);
        var total = subtotal - descuento + iva;
        bool softi = string.Equals(emisor.PlantillaPdf, "softi", StringComparison.OrdinalIgnoreCase);
        void FilaComercial(IContainer box, string etiqueta, string valor, bool primera = false) =>
            box.BorderBottom(1).BorderColor(border).Row(line =>
            {
                var label = line.RelativeItem(1.05f);
                var amount = line.RelativeItem();
                label = primera ? FranjaCotizacion(label, background, radius, true, false) : label.Background(background);
                amount = primera ? FranjaCotizacion(amount, "#FFFFFF", radius, false, true) : amount.Background("#FFFFFF");
                label.Padding(6).Text(etiqueta).Bold().FontColor(ink);
                var value = amount.Padding(6);
                value.Text(t =>
                {
                    t.AlignRight();
                    t.Span(valor).FontColor(ink);
                });
            });
        void TituloComercial(IContainer box, string titulo, bool izquierda = true, bool derecha = true) =>
            FranjaCotizacion(box, background, radius, izquierda, derecha).Padding(6).Text(t =>
        {
            if (softi) t.Span("●  ").FontColor(accent);
            t.Span(titulo).Bold();
        });
        return Document.Create(document => document.Page(page =>
        {
            page.Size(PageSizes.Letter);
            page.Margin(softi ? 48 : 32);
            page.DefaultTextStyle(s => s.FontFamily("Arial").FontSize(9).FontColor(ink));
            page.Header().PaddingBottom(12).BorderBottom(1).BorderColor(border).PaddingBottom(10).Row(row =>
            {
                row.RelativeItem().Column(left =>
                {
                    if (logo is { Length: > 0 }) left.Item().Height(42).Image(logo).FitArea();
                    left.Item().Text(emisor.RazonSocial).Bold().FontSize(13);
                    void DatoEmisor(string etiqueta, string valor) => left.Item().Text(t =>
                    {
                        t.Span(etiqueta + ": ").Bold().FontColor("#62646E");
                        t.Span(valor);
                    });
                    DatoEmisor("RFC Emisor", emisor.Rfc);
                    if (telefonos.Length > 0) DatoEmisor("Teléfono", telefonos);
                    if (!string.IsNullOrWhiteSpace(emisor.CorreoComercial))
                        DatoEmisor("Correo", emisor.CorreoComercial);
                    DatoEmisor("Ubicación", Domicilio(emisor));
                });
                row.RelativeItem(.9f).PaddingLeft(12).AlignTop().Element(box => RoundedBox(box, Colors.White, border, radius, 1, body => body.Column(col =>
                {
                    FranjaCotizacion(col.Item(), accent, radius, true, true)
                        .Padding(7).Text("COTIZACIÓN COMERCIAL").Bold().FontColor(Colors.White);
                    void Dato(string etiqueta, string valor) => col.Item().BorderTop(1).BorderColor(border).Row(line =>
                    {
                        var label = line.ConstantItem(96);
                        if (etiqueta == "Moneda")
                            label = FranjaCotizacion(label, background, radius, true, false, inferior: true);
                        else label = label.Background(background);
                        label.Padding(5).Text(etiqueta).Bold();
                        line.RelativeItem().Padding(5).Text(valor);
                    });
                    Dato("Folio cotización", cotizacion.Folio.ToString("D6"));
                    Dato("Fecha de emisión", cotizacion.CreatedAt.ToString("yyyy-MM-dd"));
                    if (vigencia.Length > 0) Dato("Vigencia", vigencia);
                    if (entrega.Length > 0) Dato("Tiempo de entrega", entrega);
                    Dato("Moneda", "MXN - Peso mexicano");
                })));
            });
            page.Content().Column(col =>
            {
                col.Spacing(12);
                col.Item().Element(box => RoundedBox(box, Colors.White, border, radius, 1, body => body.Row(row =>
                {
                    row.RelativeItem(1.23f).Column(client =>
                    {
                        TituloComercial(client.Item(), "DATOS DEL CLIENTE", derecha: vigencia.Length == 0 && entrega.Length == 0);
                        client.Item().Padding(8).Column(datos =>
                        {
                            datos.Spacing(3);
                            datos.Item().Text(cotizacion.ReceptorNombre).Bold();
                            datos.Item().Text($"RFC: {cotizacion.ReceptorRfc}");
                            if (correoCliente.Length > 0) datos.Item().Text($"Correo: {correoCliente}");
                        });
                    });
                    if (vigencia.Length > 0 || entrega.Length > 0)
                        row.RelativeItem().BorderLeft(1).BorderColor(border).Column(terms =>
                        {
                            TituloComercial(terms.Item(), "CONDICIONES COMERCIALES", izquierda: false);
                            terms.Item().Padding(8).Column(datos =>
                            {
                                datos.Spacing(3);
                                if (entrega.Length > 0) datos.Item().Text($"Tiempo de entrega: {entrega}");
                                if (vigencia.Length > 0) datos.Item().Text($"Vigencia: {vigencia}");
                            });
                        });
                })));
                col.Item().Element(box => RoundedBox(box, Colors.White, border, radius, 1, body => body.Table(table =>
                {
                    table.ColumnsDefinition(c => { c.ConstantColumn(45); c.RelativeColumn(1.25f); c.RelativeColumn(3); c.RelativeColumn(1.3f); c.RelativeColumn(1.3f); });
                    table.Header(h =>
                    {
                        foreach (var title in new[] { "CANT.", "PRODUCTO", "DESCRIPCIÓN", "PRECIO UNIT.", "IMPORTE" })
                            FranjaCotizacion(h.Cell(), accent, radius, title == "CANT.", title == "IMPORTE").Padding(7).Text(t =>
                            {
                                if (title is "PRECIO UNIT." or "IMPORTE") t.AlignRight();
                                t.Span(title).Bold().FontColor(Colors.White);
                            });
                    });
                    foreach (var c in conceptos)
                    {
                        foreach (var value in new[] { c.Quantity.ToString("0.######"), string.IsNullOrWhiteSpace(c.InternalCode) ? c.SatCode ?? "" : c.InternalCode, c.Description })
                            table.Cell().BorderBottom(1).BorderColor(border).Padding(7).Text(value);
                        table.Cell().BorderBottom(1).BorderColor(border).Padding(7).Text(t => { t.AlignRight(); t.Span(Money(c.UnitPrice)); });
                        table.Cell().BorderBottom(1).BorderColor(border).Padding(7).Text(t => { t.AlignRight(); t.Span(Money(c.Importe)); });
                    }
                })));
                col.Item().ShowEntire().Row(row =>
                {
                    row.RelativeItem(1.23f).AlignTop().Element(box => RoundedBox(box, Colors.White, border, radius, 1, body => body.Column(summary =>
                    {
                        TituloComercial(summary.Item(), "IMPORTE CON LETRA");
                        summary.Item().Padding(8).Column(datos =>
                        {
                            datos.Spacing(3);
                            datos.Item().Text(ImporteConLetra(total).ToUpperInvariant()).Bold();
                        });
                    })));
                    row.RelativeItem().PaddingLeft(10).AlignTop().Element(box => RoundedBox(box, Colors.White, border, radius, 1, body => body.Column(totals =>
                    {
                        FilaComercial(totals.Item(), "Subtotal", Money(subtotal), primera: true);
                        if (descuento != 0) FilaComercial(totals.Item(), "Descuento", Money(descuento));
                        FilaComercial(totals.Item(), "IVA", Money(iva));
                        FranjaCotizacion(totals.Item(), accent, radius, true, true, inferior: true).Padding(6).Row(line =>
                        {
                            line.RelativeItem(1.05f).Text("TOTAL MXN").Bold().FontColor(Colors.White);
                            line.RelativeItem().Text(t => { t.AlignRight(); t.Span(Money(total)).FontColor(Colors.White); });
                        });
                    })));
                });
                if (softi && (vigencia.Length > 0 || entrega.Length > 0))
                    col.Item().Element(box => RoundedBox(box, Colors.White, border, radius, 1, body => body.Column(notes =>
                    {
                        TituloComercial(notes.Item(), "OBSERVACIONES Y CONDICIONES DE ENTREGA");
                        notes.Item().Padding(8).Column(datos =>
                        {
                            datos.Spacing(3);
                            if (entrega.Length > 0) datos.Item().Text(t =>
                            {
                                t.Span("•  ");
                                t.Span("Tiempo de entrega: ").Bold();
                                t.Span(entrega);
                            });
                            if (vigencia.Length > 0) datos.Item().Text(t =>
                            {
                                t.Span("•  ");
                                t.Span("Vigencia: ").Bold();
                                t.Span("Esta cotización es válida hasta el ");
                                t.Span(vigenciaLarga).Bold();
                                t.Span(".");
                            });
                        });
                    })));
            });
            page.Footer().BorderTop(1).BorderColor(border).PaddingTop(7).DefaultTextStyle(s => s.FontSize(7).FontColor(Muted)).Row(row =>
            {
                row.RelativeItem().Text($"Cotización comercial · {emisor.RazonSocial} ({emisor.Rfc}) · No es un CFDI");
                row.ConstantItem(78).Text(t => { t.AlignRight(); t.Span("Página "); t.CurrentPageNumber(); t.Span(" de "); t.TotalPages(); });
            });
        })).GeneratePdf();
    }

    private static IContainer FranjaCotizacion(IContainer container, string fill, float radius, bool izquierda, bool derecha, bool inferior = false)
    {
        if (radius <= 0 || (!izquierda && !derecha)) return container.Background(fill);
        IContainer primary = null!;
        container.Layers(layers =>
        {
            layers.Layer().Svg(size =>
            {
                var r = Math.Min(radius, Math.Min(size.Width / 2, size.Height));
                var l = izquierda ? r : 0;
                var right = derecha ? r : 0;
                var w = size.Width;
                var h = size.Height;
                var path = FormattableString.Invariant($"M 0 {h} V {l} Q 0 0 {l} 0 H {w - right} Q {w} 0 {w} {right} V {h} Z");
                var transform = inferior ? FormattableString.Invariant($" transform='translate(0 {h}) scale(1 -1)'") : "";
                return FormattableString.Invariant($"<svg xmlns='http://www.w3.org/2000/svg' width='{w}' height='{h}'><path d='{path}' fill='{fill}'{transform}/></svg>");
            });
            primary = layers.PrimaryLayer();
        });
        return primary;
    }

    public byte[] GenerarAcuseCancelacion(string xml)
    {
        try
        {
            XDocument source = XDocument.Parse(xml);
            XElement acuse = source.Root ?? throw new FacturacionException("El XML no contiene un acuse de cancelación.");
            XElement? folios = Elemento(source, "Folios");
            return Document.Create(document => document.Page(page =>
            {
                page.Size(PageSizes.Letter);
                page.Margin(42);
                page.DefaultTextStyle(style => style.FontFamily("Arial").FontSize(10).FontColor(Ink));
                page.Content().Column(column =>
                {
                    column.Spacing(16);
                    column.Item().Background(Green).Padding(18).Text("CARTI  |  ACUSE DE CANCELACIÓN").FontColor(Colors.White).Bold().FontSize(17);
                    column.Item().Border(1).BorderColor(Border).Padding(18).Column(details =>
                    {
                        details.Spacing(10);
                        LabelValue(details, "Fecha del acuse", Atributo(acuse, "Fecha"));
                        LabelValue(details, "RFC emisor", Atributo(acuse, "RfcEmisor"));
                        LabelValue(details, "UUID", ValorElemento(folios, "UUID"));
                        LabelValue(details, "Estatus UUID", ValorElemento(folios, "EstatusUUID"));
                    });
                    column.Item().Text("El presente documento representa el acuse XML emitido por el servicio de cancelación. El XML original conserva la firma y los datos criptográficos de la respuesta.").FontColor(Muted).LineHeight(1.35f);
                });
            })).GeneratePdf();
        }
        catch (FacturacionException) { throw; }
        catch (Exception exception) { throw new FacturacionException("No fue posible generar el PDF del acuse de cancelación.", exception); }
    }

    private static byte[] GenerarCartiVerde(CfdiPrintData data) => Document.Create(document => document.Page(page =>
    {
        page.Size(PageSizes.Letter);
        page.Margin(30);
        page.DefaultTextStyle(style => style.FontFamily("Arial").FontSize(8).FontColor(Ink));
        page.Header().Element(header => EncabezadoVerde(header, data));
        page.Content().PaddingTop(14).Column(column =>
        {
            column.Spacing(10);
            column.Item().Element(content => ReceptorVerde(content, data));
            column.Item().Element(content => ConceptosVerde(content, data));
            column.Item().Element(content => TotalesVerde(content, data));
            column.Item().Element(content => CertificacionVerde(content, data));
        });
        page.Footer().PaddingTop(8).BorderTop(1).BorderColor(Border).Row(row =>
        {
            row.RelativeItem().Text("Este documento es una representación impresa de un CFDI 4.0").FontSize(7).FontColor(Muted);
            row.ConstantItem(70).AlignRight().DefaultTextStyle(style => style.FontSize(7).FontColor(Muted)).Text(text => { text.Span("Página "); text.CurrentPageNumber(); text.Span(" de "); text.TotalPages(); });
        });
    })).GeneratePdf();

    private static byte[] GenerarClasica(CfdiPrintData data) => Document.Create(document => document.Page(page =>
    {
        page.Size(PageSizes.Letter);
        page.Margin(26);
        page.DefaultTextStyle(style => style.FontFamily("Arial").FontSize(7.5f).FontColor("#202124"));
        page.Header().Element(header => EncabezadoClasico(header, data));
        page.Content().PaddingTop(8).Column(column =>
        {
            column.Spacing(8);
            column.Item().Element(content => ReceptorClasico(content, data));
            column.Item().Element(content => ConceptosClasico(content, data));
            column.Item().Element(content => ResumenClasico(content, data));
            column.Item().Element(content => SellosClasico(content, data));
        });
        page.Footer().AlignRight().DefaultTextStyle(style => style.FontSize(7).Bold()).Text(text => { text.Span("CFDI 4.0  |  Página "); text.CurrentPageNumber(); text.Span(" de "); text.TotalPages(); });
    })).GeneratePdf();

    private static byte[] GenerarSofti(CfdiPrintData data) => Document.Create(document => document.Page(page =>
    {
        page.Size(PageSizes.Letter);
        page.MarginHorizontal(40);
        page.MarginVertical(32);
        page.DefaultTextStyle(style => style.FontFamily("Arial").FontSize(7.4f).FontColor(SoftiInk));
        page.Content().Column(column =>
        {
            column.Spacing(9);
            column.Item().Element(content => EncabezadoSofti(content, data));
            column.Item().LineHorizontal(1).LineColor(SoftiBorder);
            column.Item().Element(content => ReceptorSofti(content, data));
            column.Item().Element(content => ConceptosSofti(content, data));
            column.Item().Element(content => TotalesSofti(content, data));
            column.Item().Element(content => CertificacionSofti(content, data));
        });
        page.Footer().PaddingTop(8).BorderTop(1).BorderColor("#D7DFEA").Row(row =>
        {
            row.RelativeItem().Text("Este documento es una representación impresa de un CFDI 4.0").FontSize(7).FontColor("#536681");
            row.ConstantItem(65).Text(text => { text.AlignRight(); text.Span("Página "); text.CurrentPageNumber(); text.Span(" de "); text.TotalPages(); });
        });
    })).GeneratePdf();

    private static void EncabezadoSofti(IContainer container, CfdiPrintData data) => container.Row(row =>
    {
        row.RelativeItem(1.15f).Column(left =>
        {
            left.Item().Height(42).Element(logo => DibujarLogoSolo(logo, data));
            left.Item().PaddingTop(7).Text(data.EmisorNombre).Bold().FontSize(10);
            left.Item().PaddingTop(2).Text(text => { text.Span("RFC Emisor: ").Bold().FontColor(Muted); text.Span(data.EmisorRfc); });
            left.Item().Text(text => { text.Span("Régimen Fiscal: ").Bold().FontColor(Muted); text.Span(data.EmisorRegimen); });
            left.Item().Text(text => { text.Span("Domicilio Fiscal: ").Bold().FontColor(Muted); text.Span(data.DomicilioEmisor); });
        });
        row.ConstantItem(14);
        row.RelativeItem().Element(card => RoundedBox(card, Colors.White, SoftiBorder, 10, 0, body => body.Column(column =>
        {
            FranjaCotizacion(column.Item(), SoftiOrange, 10, true, true)
                .PaddingVertical(8).PaddingHorizontal(10).Text("COMPROBANTE FISCAL DIGITAL · CFDI 4.0").Bold().FontColor(Colors.White).FontSize(8);
            SoftiHeaderRow(column, "Serie / Folio", $"{data.Serie}-{data.Folio}".Trim('-'));
            SoftiHeaderRow(column, "Tipo Comprobante", "I - Ingreso");
            SoftiHeaderRow(column, "Folio Fiscal (UUID)", data.Uuid);
            SoftiHeaderRow(column, "Fecha de Emisión", data.FechaEmision);
            SoftiHeaderRow(column, "Fecha Certificación", data.FechaTimbrado);
            SoftiHeaderRow(column, "Lugar Expedición", data.LugarExpedicion);
            SoftiHeaderRow(column, "No. Certificado CSD", data.NoCertificado, false);
        })));
    });

    private static void ReceptorSofti(IContainer container, CfdiPrintData data) => RoundedBox(container, Colors.White, SoftiBorder, 10, 0, body => body.Column(column =>
    {
        FranjaCotizacion(column.Item(), SoftiPaper, 10, true, true).Row(row =>
        {
            row.RelativeItem().Padding(8).Text(text => { text.Span("●  ").FontColor(SoftiOrange); text.Span("DATOS DEL RECEPTOR").Bold(); });
            row.RelativeItem().BorderLeft(1).BorderColor(SoftiBorder).Padding(8).Text(text => { text.Span("●  ").FontColor(SoftiOrange); text.Span("CONFIGURACIÓN FISCAL CFDI 4.0").Bold(); });
        });
        column.Item().Row(row =>
        {
            row.RelativeItem().Padding(9).Column(left =>
            {
                SoftiLabelValue(left, "Nombre / Razón Social", data.ReceptorNombre);
                SoftiLabelValue(left, "RFC Receptor", data.ReceptorRfc);
                SoftiLabelValue(left, "Domicilio Fiscal (C.P.)", data.DomicilioReceptor);
                SoftiLabelValue(left, "Régimen Fiscal Receptor", data.ReceptorRegimen);
            });
            row.RelativeItem().BorderLeft(1).BorderColor(SoftiBorder).Padding(9).Column(right =>
            {
                SoftiLabelValue(right, "Uso de CFDI", data.UsoCfdi);
                SoftiLabelValue(right, "Exportación", data.Exportacion);
                SoftiLabelValue(right, "Método de Pago", data.MetodoPago);
                SoftiLabelValue(right, "Forma de Pago", data.FormaPago);
            });
        });
    }));

    private static void ConceptosSofti(IContainer container, CfdiPrintData data) => RoundedBox(container, Colors.White, SoftiBorder, 10, 0, body => body.Table(table =>
    {
        table.ColumnsDefinition(columns =>
        {
            columns.RelativeColumn(.85f); columns.RelativeColumn(.5f); columns.RelativeColumn(.72f);
            columns.RelativeColumn(2.8f); columns.RelativeColumn(.78f); columns.RelativeColumn(.78f);
        });
        table.Header(header =>
        {
            foreach (string title in new[] { "CLAVE\nPROD/SERV", "CANT.", "CLAVE\nUNIDAD", "DESCRIPCION", "VALOR\nUNITARIO", "IMPORTE" })
                FranjaCotizacion(header.Cell(), SoftiOrange, 10, title == "CLAVE\nPROD/SERV", title == "IMPORTE")
                    .Padding(7).Text(title).Bold().FontColor(Colors.White).FontSize(7);
        });
        var remaining = data.Conceptos.Count;
        foreach (PrintConcept concept in data.Conceptos)
        {
            bool separator = --remaining > 0;
            SoftiConceptCell(table, concept.Clave, separator);
            SoftiConceptCell(table, concept.Cantidad, separator);
            SoftiConceptContainer(table, separator).Column(unit =>
            {
                unit.Item().Text(concept.ClaveUnidad);
                unit.Item().PaddingTop(2).Text(concept.Unidad).FontFamily("Courier New").FontSize(6.5f).FontColor(Muted);
            });
            SoftiConceptContainer(table, separator).Column(description =>
            {
                description.Item().Text(concept.Descripcion).Bold();
                description.Item().PaddingTop(3).Text($"Impuesto: IVA Trasladado {Porcentaje(concept.Tasa)} · Objeto: {concept.ObjetoImp}").FontColor(Muted).FontSize(6.7f);
            });
            SoftiConceptCell(table, Dinero(concept.ValorUnitario), separator, right: true);
            SoftiConceptCell(table, Dinero(concept.Importe), separator, right: true);
        }
    }));

    private static void TotalesSofti(IContainer container, CfdiPrintData data) => container.Row(row =>
    {
        row.RelativeItem(1.25f).AlignTop().Element(card => RoundedBox(card, Colors.White, SoftiBorder, 10, 0, body => body.Column(column =>
        {
            SoftiSummaryRow(column, "Importe con Letra", ImporteConLetra(data.Total).ToUpperInvariant(), primera: true);
            SoftiSummaryRow(column, "Moneda / Tipo Cambio", "MXN - Peso Mexicano · T.C. 1.0000");
            SoftiSummaryRow(column, "No. Certificado SAT", data.NoCertificadoSat, false);
        })));
        row.ConstantItem(12);
        row.RelativeItem().AlignTop().Element(card => RoundedBox(card, Colors.White, SoftiBorder, 10, 0, body => body.Column(column =>
        {
            SoftiTotalRow(column, "Subtotal", data.Subtotal, primera: true);
            SoftiTotalRow(column, "Descuento", data.Descuento);
            SoftiTotalRow(column, "IVA Trasladado (16%)", data.Impuestos);
            SoftiTotalRow(column, "Retenciones (ISR / IVA)", 0);
            FranjaCotizacion(column.Item(), SoftiOrange, 10, true, true, inferior: true).PaddingVertical(7).PaddingHorizontal(9).Row(total =>
            {
                total.RelativeItem().Text("TOTAL MXN").Bold().FontColor(Colors.White).FontSize(9);
                total.ConstantItem(90).Text(text => { text.AlignRight(); text.Span(Dinero(data.Total)).Bold().FontColor(Colors.White).FontSize(9); });
            });
        })));
    });

    private static void CertificacionSofti(IContainer container, CfdiPrintData data) => RoundedBox(container, Colors.White, SoftiBorder, 10, 0, body => body.Column(column =>
    {
        FranjaCotizacion(column.Item(), SoftiPaper, 10, true, true).Padding(8).Text(text =>
        {
            text.Span("●  ").FontColor(SoftiOrange);
            text.Span("CERTIFICACIÓN DIGITAL DEL SAT · TIMBRE FISCAL DIGITAL").Bold();
        });
        column.Item().Padding(9).Row(row =>
        {
            row.ConstantItem(92).PaddingHorizontal(6).Column(qr =>
            {
                qr.Item().Width(80).Height(80).Image(data.Qr).FitArea();
                qr.Item().Width(80).Text(text => { text.AlignCenter(); text.Span("Verificación SAT").FontSize(6).FontColor(Muted); });
            });
            row.RelativeItem().PaddingLeft(8).Column(details =>
            {
                SoftiSeal(details, "CADENA ORIGINAL DEL COMPLEMENTO DE CERTIFICACIÓN DIGITAL DEL SAT", data.CadenaOriginal);
                SoftiSeal(details, "SELLO DIGITAL DEL CFDI (EMISOR)", data.SelloCfdi);
                SoftiSeal(details, "SELLO DIGITAL DEL SAT", data.SelloSat);
            });
        });
    }));

    private static void EncabezadoVerde(IContainer container, CfdiPrintData data) => container.Row(row =>
    {
        row.RelativeItem(1.1f).Column(left =>
        {
            left.Item().Height(50).Element(logo => DibujarLogo(logo, data));
            left.Item().PaddingTop(8).Text(data.EmisorNombre).Bold().FontSize(12).FontColor(DeepGreen);
            left.Item().Text($"RFC: {data.EmisorRfc}").FontColor(Muted);
            left.Item().Text($"Régimen fiscal: {data.EmisorRegimen}").FontColor(Muted);
            left.Item().Text(data.DomicilioEmisor).FontColor(Muted);
        });
        row.RelativeItem(.95f).PaddingLeft(14).Border(1).BorderColor(Border).Column(card =>
        {
            card.Item().Background(Green).PaddingVertical(8).PaddingHorizontal(10).Text("COMPROBANTE FISCAL DIGITAL · CFDI 4.0").FontColor(Colors.White).Bold().FontSize(8);
            HeaderRow(card, "Serie / Folio", $"{data.Serie} {data.Folio}".Trim());
            HeaderRow(card, "Tipo", "I - Ingreso");
            HeaderRow(card, "Folio fiscal", data.Uuid);
            HeaderRow(card, "Fecha emisión", data.FechaEmision);
            HeaderRow(card, "Fecha certificación", data.FechaTimbrado);
            HeaderRow(card, "No. certificado CSD", data.NoCertificado);
        });
    });

    private static void ReceptorVerde(IContainer container, CfdiPrintData data) => container.Border(1).BorderColor(Border).Row(row =>
    {
        row.RelativeItem().Padding(10).Column(column =>
        {
            SectionTitle(column, "DATOS DEL RECEPTOR");
            LabelValue(column, "Nombre / Razón social", data.ReceptorNombre);
            LabelValue(column, "RFC", data.ReceptorRfc);
            LabelValue(column, "Domicilio fiscal", data.DomicilioReceptor);
            LabelValue(column, "Régimen fiscal", data.ReceptorRegimen);
        });
        row.RelativeItem().BorderLeft(1).BorderColor(Border).Padding(10).Column(column =>
        {
            SectionTitle(column, "CONFIGURACIÓN FISCAL");
            LabelValue(column, "Uso CFDI", data.UsoCfdi);
            LabelValue(column, "Exportación", data.Exportacion);
            LabelValue(column, "Método de pago", data.MetodoPago);
            LabelValue(column, "Forma de pago", data.FormaPago);
        });
    });

    private static void ConceptosVerde(IContainer container, CfdiPrintData data) => container.Border(1).BorderColor(Border).Table(table =>
    {
        table.ColumnsDefinition(columns =>
        {
            columns.RelativeColumn(.75f); columns.RelativeColumn(.45f); columns.RelativeColumn(.7f);
            columns.RelativeColumn(2.6f); columns.RelativeColumn(.75f); columns.RelativeColumn(.8f);
        });
        table.Header(header =>
        {
            foreach (string title in new[] { "CLAVE SAT", "CANT.", "UNIDAD", "DESCRIPCIÓN", "VALOR UNIT.", "IMPORTE" })
                header.Cell().Background(Green).Padding(6).Text(title).FontColor(Colors.White).Bold().FontSize(7);
        });
        foreach (PrintConcept concept in data.Conceptos)
        {
            ConceptCell(table, concept.Clave); ConceptCell(table, concept.Cantidad); ConceptCell(table, concept.Unidad);
            table.Cell().BorderBottom(1).BorderColor(Border).Padding(7).Column(column =>
            {
                column.Item().Text(concept.Descripcion).Bold();
                column.Item().PaddingTop(2).Text($"Objeto impuesto {concept.ObjetoImp} · IVA {concept.Tasa}").FontSize(6.5f).FontColor(Muted);
            });
            ConceptCell(table, Dinero(concept.ValorUnitario), true); ConceptCell(table, Dinero(concept.Importe), true);
        }
    });

    private static void TotalesVerde(IContainer container, CfdiPrintData data) => container.Row(row =>
    {
        row.RelativeItem().Border(1).BorderColor(Border).Padding(10).Column(column =>
        {
            SectionTitle(column, "DATOS DE PAGO");
            LabelValue(column, "Importe con letra", ImporteConLetra(data.Total));
            LabelValue(column, "Moneda", "MXN - Peso mexicano");
            LabelValue(column, "Forma de pago", data.FormaPago);
            LabelValue(column, "Método de pago", data.MetodoPago);
            LabelValue(column, "No. certificado SAT", data.NoCertificadoSat);
        });
        row.ConstantItem(14);
        row.ConstantItem(225).AlignTop().Border(1).BorderColor(Border).Column(column =>
        {
            TotalRow(column, "Subtotal", data.Subtotal);
            TotalRow(column, "Descuento", data.Descuento);
            TotalRow(column, "IVA trasladado", data.Impuestos);
            column.Item().Background(Green).Padding(8).Row(total =>
            {
                total.RelativeItem().Text("TOTAL MXN").Bold().FontColor(Colors.White).FontSize(10);
                total.ConstantItem(88).Text(text => { text.AlignRight(); text.Span(Dinero(data.Total)).Bold().FontColor(Gold).FontSize(11); });
            });
        });
    });

    private static void CertificacionVerde(IContainer container, CfdiPrintData data) => container.Border(1).BorderColor(Border).Column(column =>
    {
        column.Item().Background(Paper).Padding(8).Text("CERTIFICACIÓN DIGITAL DEL SAT · TIMBRE FISCAL DIGITAL").Bold().FontSize(8).FontColor(DeepGreen);
        column.Item().Padding(10).Row(row =>
        {
            row.ConstantItem(105).PaddingHorizontal(7.5f).Column(qr =>
            {
                qr.Item().Width(90).Height(90).Image(data.Qr).FitArea();
                qr.Item().Width(90).Text(text =>
                {
                    text.AlignCenter();
                    text.Span("Verificación SAT").FontSize(6).FontColor(Muted);
                });
            });
            row.RelativeItem().PaddingLeft(10).Column(details =>
            {
                Seal(details, "CADENA ORIGINAL DEL COMPLEMENTO DE CERTIFICACIÓN", data.CadenaOriginal);
                Seal(details, "SELLO DIGITAL DEL CFDI", data.SelloCfdi);
                Seal(details, "SELLO DIGITAL DEL SAT", data.SelloSat);
            });
        });
    });

    private static void EncabezadoClasico(IContainer container, CfdiPrintData data) => container.Row(row =>
    {
        row.ConstantItem(130).Height(100).Element(logo => DibujarLogo(logo, data));
        row.RelativeItem().PaddingHorizontal(10).Column(column =>
        {
            column.Item().Text(data.EmisorNombre).Bold().FontSize(12);
            column.Item().Text($"RFC: {data.EmisorRfc}").FontSize(9);
            column.Item().Text($"Régimen fiscal: {data.EmisorRegimen}");
            column.Item().Text($"Lugar de expedición: {data.LugarExpedicion}");
            column.Item().PaddingTop(7).Background("#F0F1F2").Padding(6).Row(info =>
            {
                info.RelativeItem().Text($"FECHA\n{data.FechaEmision}");
                info.RelativeItem().Text($"FOLIO\n{data.Serie}{data.Folio}").Bold();
            });
        });
        row.ConstantItem(220).Column(column =>
        {
            ClassicHeaderValue(column, "FOLIO FISCAL (UUID)", data.Uuid);
            ClassicHeaderValue(column, "N° CERTIFICADO EMISOR", data.NoCertificado);
            ClassicHeaderValue(column, "N° CERTIFICADO SAT", data.NoCertificadoSat);
        });
    });

    private static void ReceptorClasico(IContainer container, CfdiPrintData data) => container.Border(1).Padding(6).Row(row =>
    {
        row.RelativeItem(1.6f).Text($"RECEPTOR\n{data.ReceptorNombre}").Bold();
        row.RelativeItem().Text($"RFC\n{data.ReceptorRfc}");
        row.RelativeItem().Text($"DOMICILIO FISCAL\n{data.DomicilioReceptor}");
        row.RelativeItem().Text($"RÉGIMEN FISCAL\n{data.ReceptorRegimen}");
    });

    private static void ConceptosClasico(IContainer container, CfdiPrintData data) => container.Table(table =>
    {
        table.ColumnsDefinition(columns => { columns.RelativeColumn(.5f); columns.RelativeColumn(.75f); columns.RelativeColumn(2.3f); columns.RelativeColumn(.7f); columns.RelativeColumn(.75f); columns.RelativeColumn(.75f); });
        table.Header(header =>
        {
            foreach (string title in new[] { "CANT.", "CÓDIGO", "PRODUCTO / SERVICIO", "UNIDAD", "PRECIO", "IMPORTE" })
                header.Cell().Background("#ECEDEF").Padding(5).Text(title).Bold().FontSize(7);
        });
        foreach (PrintConcept concept in data.Conceptos)
        {
            ConceptCell(table, concept.Cantidad); ConceptCell(table, concept.NoIdentificacion); ConceptCell(table, concept.Descripcion);
            ConceptCell(table, concept.Unidad); ConceptCell(table, Dinero(concept.ValorUnitario), true); ConceptCell(table, Dinero(concept.Importe), true);
        }
    });

    private static void ResumenClasico(IContainer container, CfdiPrintData data) => container.Row(row =>
    {
        row.RelativeItem(1.8f).Border(1).Column(column =>
        {
            ClassicSummaryRow(column, "IMPORTE CON LETRA", ImporteConLetra(data.Total));
            ClassicSummaryRow(column, "FORMA DE PAGO", data.FormaPago);
            ClassicSummaryRow(column, "MÉTODO DE PAGO", data.MetodoPago);
            ClassicSummaryRow(column, "USO DEL CFDI", data.UsoCfdi);
            ClassicSummaryRow(column, "EXPORTACIÓN", data.Exportacion);
        });
        row.ConstantItem(12);
        row.RelativeItem().Column(column =>
        {
            TotalRow(column, "SUBTOTAL", data.Subtotal); TotalRow(column, "DESCUENTO", data.Descuento); TotalRow(column, "IVA", data.Impuestos);
            column.Item().Background("#34343E").Padding(6).Row(total => { total.RelativeItem().Text("TOTAL").Bold().FontColor(Colors.White); total.ConstantItem(82).Text(text => { text.AlignRight(); text.Span(Dinero(data.Total)).Bold().FontColor(Colors.White); }); });
        });
    });

    private static void SellosClasico(IContainer container, CfdiPrintData data) => container.Row(row =>
    {
        row.RelativeItem().Column(column =>
        {
            Seal(column, "SELLO DIGITAL DEL EMISOR", data.SelloCfdi);
            Seal(column, "SELLO DIGITAL SAT", data.SelloSat);
            Seal(column, "CADENA ORIGINAL TFD", data.CadenaOriginal);
        });
        row.ConstantItem(14);
        row.ConstantItem(150).PaddingHorizontal(5).Column(qr =>
        {
            qr.Item().Width(140).Height(140).Image(data.Qr).FitArea();
            qr.Item().Width(140).Text(text => { text.AlignCenter(); text.Span("Verificación SAT").Bold(); });
        });
    });

    private static void RoundedBox(
        IContainer container,
        string fill,
        string border,
        float radius,
        float padding,
        Action<IContainer> content) => container.Layers(layers =>
    {
        layers.Layer().Svg(size =>
        {
            string width = size.Width.ToString("0.##", CultureInfo.InvariantCulture);
            string height = size.Height.ToString("0.##", CultureInfo.InvariantCulture);
            string rectWidth = Math.Max(0, size.Width - 1).ToString("0.##", CultureInfo.InvariantCulture);
            string rectHeight = Math.Max(0, size.Height - 1).ToString("0.##", CultureInfo.InvariantCulture);
            return $"<svg xmlns='http://www.w3.org/2000/svg' width='{width}' height='{height}'><rect x='.5' y='.5' width='{rectWidth}' height='{rectHeight}' rx='{radius}' fill='{fill}' stroke='{border}' stroke-width='1'/></svg>";
        });
        layers.PrimaryLayer().Padding(padding).Element(content);
    });

    private static void DibujarLogoSolo(IContainer container, CfdiPrintData data)
    {
        byte[]? logo = DecodeImage(data.LogoBase64);
        if (logo is not null) container.AlignLeft().Image(logo).FitArea();
    }

    private static void SoftiHeaderRow(ColumnDescriptor column, string label, string value, bool border = true)
    {
        IContainer item = column.Item();
        if (border) item = item.BorderBottom(1).BorderColor(SoftiBorder);
        item.Row(row =>
        {
            var cell = row.ConstantItem(105);
            (border ? cell.Background(SoftiPaper) : FranjaCotizacion(cell, SoftiPaper, 10, true, false, inferior: true))
                .Padding(6).Text(label).Bold().FontColor(Muted);
            row.RelativeItem().Padding(6).Text(value).FontFamily("Courier New").FontSize(6.8f);
        });
    }

    private static void SoftiLabelValue(ColumnDescriptor column, string label, string value) => column.Item().PaddingVertical(1).Text(text =>
    {
        text.Span(label + ": ").Bold().FontColor(Muted);
        text.Span(value);
    });

    private static IContainer SoftiConceptContainer(TableDescriptor table, bool separator)
    {
        IContainer cell = table.Cell();
        return (separator ? cell.BorderBottom(1).BorderColor(SoftiBorder) : cell).Padding(8);
    }

    private static void SoftiConceptCell(TableDescriptor table, string value, bool separator, bool right = false)
    {
        IContainer cell = SoftiConceptContainer(table, separator);
        if (right) cell.Text(text => { text.AlignRight(); text.Span(value); });
        else cell.Text(value);
    }

    private static void SoftiHeaderCell(IContainer container, string value) =>
        container.Padding(7).Text(value).Bold().FontColor(Colors.White).FontSize(7);

    private static void SoftiSummaryRow(ColumnDescriptor column, string label, string value, bool border = true, bool primera = false)
    {
        IContainer item = column.Item();
        if (border) item = item.BorderBottom(1).BorderColor(SoftiBorder);
        item.Row(row =>
        {
            var cell = row.ConstantItem(118);
            (primera || !border ? FranjaCotizacion(cell, SoftiPaper, 10, true, false, inferior: !border) : cell.Background(SoftiPaper))
                .Padding(7).Text(label).Bold().FontColor(Muted);
            row.RelativeItem().Padding(7).Text(value);
        });
    }

    private static void SoftiTotalRow(ColumnDescriptor column, string label, decimal value, bool primera = false) =>
        column.Item().BorderBottom(1).BorderColor(SoftiBorder).Row(row =>
        {
            var title = row.RelativeItem();
            (primera ? FranjaCotizacion(title, SoftiPaper, 10, true, false) : title.Background(SoftiPaper))
                .Padding(7).Text(label).Bold().FontColor(Muted);
            // The amount cell stays transparent so the rounded upper-right outline remains visible.
            row.ConstantItem(86).Padding(7).Text(text => { text.AlignRight(); text.Span(Dinero(value)).Bold(); });
        });

    private static void SoftiSeal(ColumnDescriptor column, string label, string value)
    {
        column.Item().PaddingBottom(2).Text(label).Bold().FontSize(6.5f);
        column.Item().PaddingBottom(5).Element(box => RoundedBox(box, SoftiPaper, SoftiBorder, 5, 4,
            content => content.Text(value).FontFamily("Courier New").FontSize(4.7f).FontColor(Muted)));
    }

    private static string Porcentaje(string tasa)
    {
        if (!decimal.TryParse(tasa, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value)) return tasa;
        return $"{value * 100:0.##}%";
    }

    private static CfdiPrintData ParseCfdi(
        XDocument document,
        EntidadFiscal? entity,
        CfdiCatalogDescriptionsDto descriptions)
    {
        XElement root = document.Root ?? throw new FacturacionException("El XML del CFDI no contiene un comprobante.");
        XElement? emisor = Elemento(document, "Emisor"); XElement? receptor = Elemento(document, "Receptor"); XElement? timbre = Elemento(document, "TimbreFiscalDigital");
        decimal total = Decimal(root, "Total"); string sello = Atributo(root, "Sello"); string uuid = Atributo(timbre, "UUID");
        string rfcEmisor = Atributo(emisor, "Rfc"); string rfcReceptor = Atributo(receptor, "Rfc");
        string qrUrl = $"https://verificacfdi.facturaelectronica.sat.gob.mx/default.aspx?id={Uri.EscapeDataString(uuid)}&re={Uri.EscapeDataString(rfcEmisor)}&rr={Uri.EscapeDataString(rfcReceptor)}&tt={total.ToString("0000000000.000000", CultureInfo.InvariantCulture)}&fe={(sello.Length > 8 ? sello[^8..] : sello)}";
        XElement? globalTaxes = root.Elements().FirstOrDefault(item => item.Name.LocalName == "Impuestos");
        List<PrintConcept> concepts = document.Descendants().Where(item => item.Name.LocalName == "Concepto").Select(item =>
        {
            XElement? tax = item.Descendants().FirstOrDefault(child => child.Name.LocalName == "Traslado");
            return new PrintConcept(Atributo(item, "ClaveProdServ"), Atributo(item, "NoIdentificacion"), Atributo(item, "Cantidad"), Atributo(item, "ClaveUnidad"), Atributo(item, "Unidad"), Atributo(item, "Descripcion"), Decimal(item, "ValorUnitario"), Decimal(item, "Importe"), Atributo(item, "ObjetoImp"), Atributo(tax, "TasaOCuota"));
        }).ToList();
        string regimenEmisor = Catalogo(Atributo(emisor, "RegimenFiscal"), descriptions.RegimenEmisor);
        string regimenReceptor = Catalogo(Atributo(receptor, "RegimenFiscalReceptor"), descriptions.RegimenReceptor);
        string usoCfdi = Catalogo(Atributo(receptor, "UsoCFDI"), descriptions.UsoCfdi);
        string exportacion = CatalogoExportacion(Atributo(root, "Exportacion"));
        string metodoPago = Catalogo(Atributo(root, "MetodoPago"), descriptions.MetodoPago);
        string formaPago = Catalogo(Atributo(root, "FormaPago"), descriptions.FormaPago);

        return new CfdiPrintData(entity?.RazonSocial ?? Atributo(emisor, "Nombre"), rfcEmisor, regimenEmisor, Domicilio(entity), entity?.LogoBase64,
            Atributo(root, "Serie"), FormatearFolio(Atributo(root, "Folio")), Atributo(root, "Fecha"), Atributo(timbre, "FechaTimbrado"), uuid, Atributo(root, "NoCertificado"), Atributo(timbre, "NoCertificadoSAT"), Atributo(root, "LugarExpedicion"),
            Atributo(receptor, "Nombre"), rfcReceptor, Atributo(receptor, "DomicilioFiscalReceptor"), regimenReceptor, usoCfdi, exportacion, metodoPago, formaPago,
            Decimal(root, "SubTotal"), Decimal(root, "Descuento"), Decimal(globalTaxes, "TotalImpuestosTrasladados"), total, sello, Atributo(timbre, "SelloSAT"), CadenaOriginal(timbre), CrearQr(qrUrl), concepts);
    }

    private static void DibujarLogo(IContainer container, CfdiPrintData data)
    {
        byte[]? logo = DecodeImage(data.LogoBase64);
        if (logo is not null) container.AlignLeft().Image(logo).FitArea();
        else container.AlignLeft().AlignMiddle().Text(data.EmisorNombre).Bold().FontSize(17).FontColor(Green);
    }

    private static byte[]? DecodeImage(string? dataUri) { if (string.IsNullOrWhiteSpace(dataUri)) return null; int comma = dataUri.IndexOf(','); if (comma < 0) return null; try { return Convert.FromBase64String(dataUri[(comma + 1)..]); } catch { return null; } }
    private static byte[] CrearQr(string value) { using QRCodeGenerator generator = new(); using QRCodeData data = generator.CreateQrCode(value, QRCodeGenerator.ECCLevel.Q); using PngByteQRCode qr = new(data); return qr.GetGraphic(8); }
    private static void HeaderRow(ColumnDescriptor column, string label, string value) => column.Item().BorderBottom(1).BorderColor(Border).Padding(5).Row(row => { row.ConstantItem(95).Text(label).Bold().FontColor(Muted); row.RelativeItem().Text(value).FontSize(7); });
    private static void SectionTitle(ColumnDescriptor column, string title) => column.Item().PaddingBottom(5).Text(title).Bold().FontColor(Green).FontSize(8);
    private static void LabelValue(ColumnDescriptor column, string label, string value) => column.Item().PaddingVertical(2).Text(text => { text.Span(label + ": ").Bold().FontColor(Muted); text.Span(value); });
    private static void ConceptCell(TableDescriptor table, string value, bool right = false) { IContainer cell = table.Cell().BorderBottom(1).BorderColor(Border).Padding(7); if (right) cell.Text(text => { text.AlignRight(); text.Span(value); }); else cell.Text(value); }
    private static void TotalRow(ColumnDescriptor column, string label, decimal value) => column.Item().BorderBottom(1).BorderColor(Border).Padding(6).Row(row => { row.RelativeItem().Text(label).Bold().FontColor(Muted); row.ConstantItem(82).Text(text => { text.AlignRight(); text.Span(Dinero(value)).Bold(); }); });
    private static void Seal(ColumnDescriptor column, string label, string value) { column.Item().PaddingBottom(2).Text(label).Bold().FontSize(6.5f); column.Item().PaddingBottom(6).Background(Paper).Padding(4).Text(value).FontFamily("Courier New").FontSize(4.8f).FontColor(Muted); }
    private static void ClassicHeaderValue(ColumnDescriptor column, string label, string value) { column.Item().Background("#ECEDEF").Padding(5).AlignCenter().Text(label).Bold(); column.Item().Padding(5).AlignCenter().Text(value).FontSize(7); }
    private static void ClassicSummaryRow(ColumnDescriptor column, string label, string value) => column.Item().BorderBottom(1).Padding(5).Row(row => { row.ConstantItem(105).Background("#34343E").Padding(3).Text(label).Bold().FontColor(Colors.White); row.RelativeItem().PaddingLeft(5).Text(value).Bold(); });
    private static XElement? Elemento(XContainer document, string localName) => document.Descendants().FirstOrDefault(item => item.Name.LocalName == localName);
    private static string Atributo(XElement? element, string localName) => element?.Attributes().FirstOrDefault(item => item.Name.LocalName == localName)?.Value ?? string.Empty;
    private static string ValorElemento(XContainer? container, string localName) => container?.Descendants().FirstOrDefault(item => item.Name.LocalName == localName)?.Value ?? "No disponible";
    private static decimal Decimal(XElement? element, string attribute) { decimal.TryParse(Atributo(element, attribute), NumberStyles.Any, CultureInfo.InvariantCulture, out decimal value); return value; }
    private static string Dinero(decimal value) => value.ToString("$#,##0.00", CultureInfo.GetCultureInfo("es-MX"));
    private static string Domicilio(EntidadFiscal? entity) => entity is null ? string.Empty : string.Join(", ", new[] { entity.Calle, entity.NumExt, entity.NumInt, entity.Colonia, entity.Ciudad, entity.Estado, $"C.P. {entity.CodigoPostal}" }.Where(value => !string.IsNullOrWhiteSpace(value)));
    private static string CadenaOriginal(XElement? timbre) => timbre is null ? string.Empty : $"||1.1|{Atributo(timbre, "UUID")}|{Atributo(timbre, "FechaTimbrado")}|{Atributo(timbre, "RfcProvCertif")}|{Atributo(timbre, "SelloCFD")}|{Atributo(timbre, "NoCertificadoSAT")}||";
    private static string Catalogo(string clave, string? descripcion) =>
        string.IsNullOrWhiteSpace(descripcion) ? clave : $"{clave} - {descripcion}";

    private static string CatalogoExportacion(string clave) => Catalogo(clave, clave switch
    {
        "01" => "No aplica",
        "02" => "Definitiva",
        "03" => "Temporal",
        "04" => "Definitiva con clave distinta a A1",
        "05" => "Temporal con clave distinta a A1",
        _ => null
    });

    private static string ImporteConLetra(decimal value)
    {
        long entero = decimal.ToInt64(decimal.Truncate(value));
        int centavos = decimal.ToInt32(decimal.Round((value - decimal.Truncate(value)) * 100, 0, MidpointRounding.AwayFromZero));
        if (centavos == 100) { entero++; centavos = 0; }
        string moneda = entero == 1 ? "peso" : "pesos";
        return $"{NumeroEnLetras(entero)} {moneda} {centavos:00}/100 M.N.";
    }

    private static string NumeroEnLetras(long value)
    {
        if (value == 0) return "Cero";
        if (value < 0) return "Menos " + NumeroEnLetras(Math.Abs(value));
        if (value >= 1_000_000_000_000) return Grupo(value, 1_000_000_000_000, "billón", "billones");
        if (value >= 1_000_000) return Grupo(value, 1_000_000, "millón", "millones");
        if (value >= 1_000) return Miles(value);
        if (value >= 100) return Centenas(value);
        if (value >= 30) return Decenas(value);
        return Unidades(value);
    }

    private static string Grupo(long value, long divisor, string singular, string plural)
    {
        long grupos = value / divisor;
        long resto = value % divisor;
        string texto = grupos == 1 ? $"Un {singular}" : $"{NumeroEnLetras(grupos)} {plural}";
        return resto == 0 ? texto : $"{texto} {NumeroEnLetras(resto)}";
    }

    private static string Miles(long value)
    {
        long miles = value / 1_000;
        long resto = value % 1_000;
        string texto = miles == 1 ? "Mil" : $"{NumeroEnLetras(miles)} mil";
        return resto == 0 ? texto : $"{texto} {NumeroEnLetras(resto)}";
    }

    private static string Centenas(long value)
    {
        if (value == 100) return "Cien";
        string[] centenas = ["", "Ciento", "Doscientos", "Trescientos", "Cuatrocientos", "Quinientos", "Seiscientos", "Setecientos", "Ochocientos", "Novecientos"];
        long resto = value % 100;
        return resto == 0 ? centenas[value / 100] : $"{centenas[value / 100]} {NumeroEnLetras(resto)}";
    }

    private static string Decenas(long value)
    {
        string[] decenas = ["", "", "Veinte", "Treinta", "Cuarenta", "Cincuenta", "Sesenta", "Setenta", "Ochenta", "Noventa"];
        long unidad = value % 10;
        if (value < 30) return Unidades(value);
        return unidad == 0 ? decenas[value / 10] : $"{decenas[value / 10]} y {Unidades(unidad)}";
    }

    private static string Unidades(long value) => value switch
    {
        1 => "Uno", 2 => "Dos", 3 => "Tres", 4 => "Cuatro", 5 => "Cinco", 6 => "Seis", 7 => "Siete", 8 => "Ocho", 9 => "Nueve",
        10 => "Diez", 11 => "Once", 12 => "Doce", 13 => "Trece", 14 => "Catorce", 15 => "Quince", 16 => "Dieciséis", 17 => "Diecisiete",
        18 => "Dieciocho", 19 => "Diecinueve", 20 => "Veinte", 21 => "Veintiuno", 22 => "Veintidós", 23 => "Veintitrés", 24 => "Veinticuatro",
        25 => "Veinticinco", 26 => "Veintiséis", 27 => "Veintisiete", 28 => "Veintiocho", 29 => "Veintinueve", _ => string.Empty
    };

    private static string FormatearFolio(string folio) => long.TryParse(folio, NumberStyles.None, CultureInfo.InvariantCulture, out long numero)
        ? numero.ToString("D6", CultureInfo.InvariantCulture) : folio;

    private sealed record PrintConcept(string Clave, string NoIdentificacion, string Cantidad, string ClaveUnidad, string Unidad, string Descripcion, decimal ValorUnitario, decimal Importe, string ObjetoImp, string Tasa);
    private sealed record CfdiPrintData(string EmisorNombre, string EmisorRfc, string EmisorRegimen, string DomicilioEmisor, string? LogoBase64, string Serie, string Folio, string FechaEmision, string FechaTimbrado, string Uuid, string NoCertificado, string NoCertificadoSat, string LugarExpedicion, string ReceptorNombre, string ReceptorRfc, string DomicilioReceptor, string ReceptorRegimen, string UsoCfdi, string Exportacion, string MetodoPago, string FormaPago, decimal Subtotal, decimal Descuento, decimal Impuestos, decimal Total, string SelloCfdi, string SelloSat, string CadenaOriginal, byte[] Qr, IReadOnlyCollection<PrintConcept> Conceptos);
}
