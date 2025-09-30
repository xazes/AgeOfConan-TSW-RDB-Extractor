namespace RdbExt.Core;

public sealed class ExtractionOptions
{
    public string OutputDir { get; set; } = "";
    // export unknown types to <output_dir>/unknown/<type_id>
    public bool Unknown { get; set; } = true;

    // Extension-level filters (post-detection). All true by default
    public bool IncludePNG { get; set; } = true;
    public bool IncludeDDS { get; set; } = true;
    public bool IncludeOGG { get; set; } = true;
    public bool IncludeJPEG { get; set; } = true;
    public bool IncludeTIFF { get; set; } = true;
    public bool IncludeXML { get; set; } = true;
    public bool IncludeMPEG { get; set; } = true;
    public bool IncludeLIP { get; set; } = true;
    public bool IncludeFCTX { get; set; } = true;
    public bool IncludeFBX { get; set; } = true;
    public bool IncludeTGA { get; set; } = true;
    public bool IncludeDAT { get; set; } = true; // generic/unknown

    // AoC and TSW flags
    public bool staticaipoinsexport { get; set; } = true;
    public bool climbingareasexport { get; set; } = true;
    public bool contentspawndataexport { get; set; } = true;
    public bool acgspawndataexport { get; set; } = true;
    public bool npcspawndataexport { get; set; } = true;
    public bool treasuredataexport { get; set; } = true;
    public bool scryscriptdataexport { get; set; } = true;
    public bool scryscriptdataexport2 { get; set; } = true;
    public bool destructibleclientdataexport { get; set; } = true;
    public bool resurrectionpointsexport { get; set; } = true;
    public bool simpledyneldataexport { get; set; } = true;
    public bool notepaddataexport { get; set; } = true;
    public bool climbingdyneldataexport { get; set; } = true;
    public bool oceanvolumesrootnodeexport { get; set; } = true;
    public bool volumetricfogsrootnodeexport { get; set; } = true;
    public bool pathfindingareasrootnodeexport { get; set; } = true;
    public bool doordyneldataexport { get; set; } = true;

    public bool textscript { get; set; } = true;
    public bool collectionlibrary { get; set; } = true;
    public bool staticapoints2 { get; set; } = true;
    public bool rivers { get; set; } = true;
    public bool patrols { get; set; } = true;
    public bool boundedareas { get; set; } = true;
    public bool staticaipoints { get; set; } = true;
    public bool exportPNG { get; set; } = true;
    public bool exportPNG2 { get; set; } = true;
    public bool scriptgroup { get; set; } = true;
    public bool animsys { get; set; } = true;

    // The Secret World flags
    public bool exportPNG3 { get; set; } = true;
    public bool exportPNG4 { get; set; } = true;
    public bool exportPNG5 { get; set; } = true;
    public bool exportPNG6 { get; set; } = true;
    public bool mpeg { get; set; } = true;
    public bool fctx1 { get; set; } = true;
    public bool fctx2 { get; set; } = true;
    public bool fctx3 { get; set; } = true;
    public bool fctx4 { get; set; } = true;
    public bool fctx5 { get; set; } = true;
    public bool jpeg { get; set; } = true;
    public bool tiff { get; set; } = true;

    public bool ogg1 { get; set; } = true;
    public bool lip { get; set; } = true;
    public bool ogg3 { get; set; } = true;

    public bool physx30collection { get; set; } = true;
    public bool decalprojectors { get; set; } = true;
    public bool effectpackage { get; set; } = true;
    public bool soundengine { get; set; } = true;
    public bool meshindexfile { get; set; } = true;
    public bool monsterdata { get; set; } = true;
    public bool bctgroup { get; set; } = true;
    public bool bctmesh { get; set; } = true;
    public bool movementset { get; set; } = true;
    public bool cars { get; set; } = true;
    public bool roomandportalsystem { get; set; } = true;
    public bool formation { get; set; } = true;
    public bool charactercreator { get; set; } = true;
    public bool boundedareacollections { get; set; } = true;
    public bool environmentsettings { get; set; } = true;
    public bool skydome { get; set; } = true;
    public bool playfielddescriptiondata { get; set; } = true;
    public bool luaarchive { get; set; } = true;
}
