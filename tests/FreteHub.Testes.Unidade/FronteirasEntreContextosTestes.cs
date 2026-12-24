using System.Reflection;
using FreteHub.Alocacao;
using FreteHub.Cargas;
using FreteHub.Frota;

namespace FreteHub.Testes.Unidade;

public class FronteirasEntreContextosTestes
{
    private const string Contratos = "FreteHub.Contracts";

    public static TheoryData<Assembly> Contextos => [typeof(ModuloFrota).Assembly, typeof(ModuloCargas).Assembly, typeof(ModuloAlocacao).Assembly];

    [Theory]
    [MemberData(nameof(Contextos))]
    public void Um_contexto_so_depende_dos_contratos(Assembly contexto)
    {
        var dependencias = contexto.GetReferencedAssemblies()
            .Select(referencia => referencia.Name!)
            .Where(nome => nome.StartsWith("FreteHub."));

        Assert.All(dependencias, nome => Assert.Equal(Contratos, nome));
    }
}
