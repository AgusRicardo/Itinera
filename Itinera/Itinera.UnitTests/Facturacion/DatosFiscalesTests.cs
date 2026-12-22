using Itinera.Domain.Common;
using Itinera.Domain.Facturacion;
using Xunit;

namespace Itinera.UnitTests.Facturacion;

public class DatosFiscalesTests
{
    [Fact]
    public void Punto_de_venta_normaliza_los_textos_y_valida_el_numero()
    {
        var puntoVenta = new PuntoVenta(3, " Web Service ", " Av. Corrientes 1234 ", "  ", " Agencia de viajes ", 1);

        Assert.Equal((3, "Web Service", "Av. Corrientes 1234", null as string, "Agencia de viajes"),
            (puntoVenta.Numero, puntoVenta.Sistema, puntoVenta.Domicilio, puntoVenta.NombreFantasia, puntoVenta.Actividad));
        Assert.Throws<ArgumentOutOfRangeException>(() => puntoVenta.Actualizar(0, "x", "x", null, "x"));
        Assert.Throws<ArgumentOutOfRangeException>(() => puntoVenta.Actualizar(100_000, "x", "x", null, "x"));
        Assert.Throws<ArgumentException>(() => puntoVenta.Actualizar(1, "x", " ", null, "x"));
    }

    [Fact]
    public void Categoria_de_iva_acepta_solo_letras_que_emite_un_responsable_inscripto()
    {
        var categoria = new CategoriaIva(6, " Monotributista ", " Monot. ", "b", TipoDocumento.Cuit, 1);

        Assert.Equal(("Monotributista", "Monot.", "B"), (categoria.Nombre, categoria.Abreviatura, categoria.LetraComprobante));
        Assert.Throws<ArgumentException>(() => categoria.Actualizar(6, "Monotributista", "Monot.", "C", TipoDocumento.Cuit));
        Assert.Throws<ArgumentOutOfRangeException>(() => categoria.Actualizar(0, "Monotributista", "Monot.", "B", TipoDocumento.Cuit));
    }

    [Fact]
    public void Las_letras_predeterminadas_son_las_de_la_planilla()
    {
        var reglas = ReglaLetraComprobante.Predeterminadas(7).ToList();
        string Letra(string emisor, string receptor)
            => reglas.Single(regla => regla.Emisor == emisor && regla.Receptor == receptor).Letra;

        Assert.Equal(66, reglas.Count);
        Assert.Equal(66, reglas.Select(regla => (regla.Emisor, regla.Receptor)).Distinct().Count());
        Assert.Equal("A", Letra("IVA RESPONSABLE INSCRITO", "Responsable Inscripto"));
        Assert.Equal("B", Letra("IVA RESPONSABLE INSCRITO", "Consumidor Final"));
        Assert.Equal("E", Letra("MONOTRIBUTISTA SOCIAL", "Cliente del Exterior"));
        Assert.Equal("C", Letra("RESPONSABLE MONOTRIBUTO", "Responsable Inscripto"));
        Assert.Equal(new Dictionary<string, int> { ["A"] = 4, ["B"] = 6, ["C"] = 50, ["E"] = 6 },
            reglas.GroupBy(regla => regla.Letra).OrderBy(grupo => grupo.Key).ToDictionary(grupo => grupo.Key, grupo => grupo.Count()));
    }

    [Fact]
    public void Una_letra_por_emisor_y_receptor_valida_sus_datos()
    {
        var regla = new ReglaLetraComprobante(" IVA EXENTO ", " Consumidor Final ", "c", 1);

        Assert.Equal(("IVA EXENTO", "Consumidor Final", "C"), (regla.Emisor, regla.Receptor, regla.Letra));
        Assert.Throws<ArgumentException>(() => regla.Actualizar("IVA EXENTO", "Consumidor Final", "Z"));
        Assert.Throws<ArgumentException>(() => regla.Actualizar(" ", "Consumidor Final", "C"));
    }

    [Theory]
    [InlineData(TipoDocumento.Cuit, "20-12345678-6", "20123456786")]
    [InlineData(TipoDocumento.Cuit, "27172543591", "27172543591")]
    [InlineData(TipoDocumento.Cuit, "20-30111222-0", "20301112220")]
    [InlineData(TipoDocumento.Dni, "30.111.222", "30111222")]
    [InlineData(TipoDocumento.Dni, "9876543", "9876543")]
    public void Un_documento_valido_queda_solo_con_numeros(TipoDocumento tipo, string numero, string esperado)
        => Assert.Equal(esperado, DocumentoFiscal.Normalizar(tipo, numero));

    [Theory]
    [InlineData(TipoDocumento.Cuit, "20-12345678-9")]
    [InlineData(TipoDocumento.Cuit, "2012345678")]
    [InlineData(TipoDocumento.Cuit, "")]
    [InlineData(TipoDocumento.Dni, "123456")]
    [InlineData(TipoDocumento.Dni, "123456789")]
    public void Un_documento_invalido_se_rechaza(TipoDocumento tipo, string numero)
        => Assert.Throws<ArgumentException>(() => DocumentoFiscal.Normalizar(tipo, numero));

    [Fact]
    public void Las_categorias_predeterminadas_son_las_de_arca()
    {
        var categorias = CategoriaIva.Predeterminadas(7).ToList();

        Assert.Equal(
            ["1 Responsable Inscripto R. Insc A", "4 Sujeto Exento Exento B", "5 Consumidor Final C. Final B"],
            categorias.Select(c => $"{c.CodigoArca} {c.Nombre} {c.Abreviatura} {c.LetraComprobante}"));
        Assert.All(categorias, categoria => Assert.Equal(7, categoria.EmpresaId));
        Assert.Equal([TipoDocumento.Cuit, TipoDocumento.Cuit, TipoDocumento.Dni], categorias.Select(c => c.TipoDocumento));
    }
}
