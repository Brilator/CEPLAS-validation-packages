#r "nuget: ARCtrl, 3.4.0"
#r "nuget: ARCtrl.QueryModel, 3.0.0-alpha.5"

open ARCtrl
open ARCtrl.QueryModel

let arcDir = System.IO.Path.Combine(__SOURCE_DIRECTORY__, "../../../../datahub-dataplant/Meristem_3D")

let arc = ARC.load arcDir


for r in arc.Runs do
  for d in r.Data do
    printfn "%s" d.Name

    let p = d.DataContext.Value.GetAbsolutePathForAssay(r.Identifier)
    printfn "%s" p

  