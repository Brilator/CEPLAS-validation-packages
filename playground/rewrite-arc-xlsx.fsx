// Loads ARC(s) and rewrites all isa.*.xlsx files with the current ARCtrl version.
// Useful for fixtures that were copy-pasted / hand-edited and can't be read by other ARCtrl-based tools.
//
// Usage: dotnet fsi playground/rewrite-arc-xlsx.fsx <arc dir> [<arc dir> ...]
// e.g.   dotnet fsi playground/rewrite-arc-xlsx.fsx tests/fixtures/02-Fails-03 tests/fixtures/04-Fails-01

#r "nuget: ARCtrl, 3.4.0"

open ARCtrl
open System.IO

let rewrite (arcDir: string) =
    let arcDir = Path.GetFullPath arcDir
    let arc = ARC.load arcDir
    // ARC.Write refuses to overwrite, so write to an empty temp dir and copy back the xlsx files only
    let tmp = Path.Combine(Path.GetTempPath(), "arc-rewrite-" + System.Guid.NewGuid().ToString("N"))
    Directory.CreateDirectory tmp |> ignore
    try
        arc.Write tmp |> ignore
        let xlsx = Directory.GetFiles(tmp, "isa.*.xlsx", SearchOption.AllDirectories)
        for f in xlsx do
            let rel = Path.GetRelativePath(tmp, f)
            File.Copy(f, Path.Combine(arcDir, rel), true)
        printfn "%s: rewrote %d xlsx file(s)" arcDir xlsx.Length
    finally
        Directory.Delete(tmp, true)

let args = fsi.CommandLineArgs |> Array.skip 1
if args.Length = 0 then
    eprintfn "Usage: dotnet fsi rewrite-arc-xlsx.fsx <arc dir> [<arc dir> ...]"
else
    for a in args do rewrite a
