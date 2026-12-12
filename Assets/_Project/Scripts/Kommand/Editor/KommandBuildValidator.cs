using System.Collections.Generic;
using System.Linq;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

public sealed class KommandBuildValidator : IPreprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPreprocessBuild(BuildReport report)
    {
        KommandLinker.LinkHandlers(out List<KommandLinkError> errors);

        if (errors.Count > 0)
            throw new BuildFailedException("Kommand validation failed:\n" + string.Join("\n", errors.Select(error => error.Message)));
    }
}
