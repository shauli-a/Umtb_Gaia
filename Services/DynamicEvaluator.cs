using System;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.CodeAnalysis.CSharp.Scripting;
using Microsoft.CodeAnalysis.Scripting;

namespace Umtb_Gaia.Services
{
    public class DynamicEvaluator
    {
        private readonly ScriptOptions _options;

        public DynamicEvaluator()
        {
            _options = ScriptOptions.Default
                .WithImports("System", "System.Math", "System.Linq")
                .WithReferences(typeof(object).Assembly, typeof(Math).Assembly, typeof(Enumerable).Assembly);
        }

        public async Task<string> RunScriptAsync(string script, string? fieldA, string? fieldB, CancellationToken cancellationToken = default)
        {
            var globals = new Globals { a = fieldA, b = fieldB };

            object? result;
            try
            {
                result = await CSharpScript.EvaluateAsync<object>(script, _options, globals, cancellationToken: cancellationToken);
            }
            catch (CompilationErrorException ex)
            {
                var diagnostics = string.Join("; ", ex.Diagnostics.Select(d => d.ToString()));
                throw new InvalidOperationException("Script compilation error: " + diagnostics);
            }

            return result?.ToString() ?? string.Empty;
        }
    }

    // Globals is an object thet represent the 2 params
    public class Globals
    {
        public string? a { get; set; }
        public string? b { get; set; }
    }
}
