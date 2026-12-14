#r "nuget: ARCtrl.QueryModel, 3.0.0-alpha.5"

open ARCtrl

let arcDir = System.IO.Path.Combine(__SOURCE_DIRECTORY__, "../../../../datahub-dataplant/Meristem_3D")

let arc = ARC.load arcDir
