using Xunit;
using Nostrability.Schemata;

public class SchemataTest {
    [Fact] public void GetKind1() => Assert.NotNull(Schemata.Get("kind1Schema"));
    [Fact] public void GetNote() => Assert.NotNull(Schemata.Get("noteSchema"));
    [Fact] public void GetNonexistent() => Assert.Null(Schemata.Get("nonexistent"));
    [Fact] public void KeysCount() => Assert.True(Schemata.Keys().Count > 100);
}
