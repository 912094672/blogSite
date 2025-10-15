using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using Microsoft.CodeAnalysis.Text;
using System.Text;

namespace BlogSite.SourceGeneratorModule
{
    [Generator]
    public class StartUpCodeGen : ISourceGenerator
    {
        public void Execute(GeneratorExecutionContext context)
        {
            MySyntaxReceiver syntaxReceiver = (MySyntaxReceiver)context.SyntaxReceiver;

            // get the recorded user class
            ClassDeclarationSyntax userClass = syntaxReceiver.ClassToAugment;
            if (userClass is null)
            {
                // if we didn't find the user class, there is nothing to do
                return;
            }

            // add the generated implementation to the compilation
            SourceText sourceText = SourceText.From($@"
using Microsoft.EntityFrameworkCore;
namespace BlogSite.UI
{{
    public partial class {userClass.Identifier}
    {{
        private void OptimizeDbContext(DbContextOptionsBuilder options)
        {{
            // generated code
            {GetContent(syntaxReceiver)}
        }}
    }}
}}", Encoding.UTF8);
            context.AddSource("StartUp.Generated.cs", sourceText);
        }

        string GetContent(MySyntaxReceiver syntaxReceiver)
        {
            if (syntaxReceiver.IsApplicationDbContextModelCreated)
                return "options.UseModel(BlogSite.UI.EfOptimize.ApplicationDbContextModel.Instance);";
            return "";
        }

        public void Initialize(GeneratorInitializationContext context)
        {
            context.RegisterForSyntaxNotifications(() => new MySyntaxReceiver());
        }
    }

    class MySyntaxReceiver : ISyntaxReceiver
    {
        public ClassDeclarationSyntax ClassToAugment { get; private set; }

        public bool IsApplicationDbContextModelCreated { get; set; } = false;

        public void OnVisitSyntaxNode(SyntaxNode syntaxNode)
        {
            SetStartupClass(syntaxNode);
            CheckOptimizeExist(syntaxNode);
        }

        void SetStartupClass(SyntaxNode syntaxNode)
        {
            if (syntaxNode is ClassDeclarationSyntax cds &&
               cds.Identifier.ValueText == "Startup")
            {
                ClassToAugment = cds;
            }
        }

        void CheckOptimizeExist(SyntaxNode syntaxNode)
        {
            if (syntaxNode is ClassDeclarationSyntax cds &&
                cds.Identifier.ValueText == "ApplicationDbContextModel")
            {
                IsApplicationDbContextModelCreated = true;
            }
        }
    }





}
