using System;

namespace RdbExt.Core;

public readonly record struct TypeInfo(string Dir1, string Dir2, string Extension, int SkipWords, bool Enabled, bool IsUnknown);

public static class TypeDirectoryMap
{
    public static TypeInfo Get(uint rawType, ExtractionOptions opt)
    {
        var type = (Types)rawType;
        // Defaults
        string dir1 = "unknown";
        string dir2 = "unknown";
        string ext = ".dat";
        int skip = 0;
        bool enabled = opt.Unknown;
        bool unknown = true;

        // Types that require 3 skipWords
        bool needsSkip = type switch
        {
            Types.STATICAIPOINSEXPORT or Types.CLIMBINGAREASEXPORT or Types.CONTENTSPAWNDATAEXPORT or Types.ACGSPAWNDATAEXPORT or
            Types.NPCSPAWNDATAEXPORT or Types.TREASUREDATAEXPORT or Types.SCRYSCRIPTDATAEXPORT or Types.SCRYSCRIPTDATAEXPORT2 or
            Types.DESTRUCTIBLECLIENTDATAEXPORT or Types.RESURRECTIONPOINTSEXPORT or Types.SIMPLEDYNELDATAEXPORT or Types.NOTEPADDATAEXPORT or
            Types.CLIMBINGDYNELDATAEXPORT or Types.OCEANVOLUMESROOTNODEEXPORT or Types.VOLUMETRICFOGSROOTNODEEXPORT or
            Types.PATHFINDINGAREASROOTNODEEXPORT or Types.DOORDYNELDATAEXPORT or Types.TEXTSCRIPT or Types.SCRIPTGROUP or
            Types.SCRIPTGROUP2 or Types.SCRIPTGROUP3 or Types.COLLECTIONLIBRARY or Types.RIVERS or Types.PATROLS or Types.BOUNDEDAREAS or
            Types.STATICAIPOINTS or Types.STATICAIPOINTS2 or Types.PNG or Types.PNG2 or Types.PNG3 or Types.PNG4 or Types.PNG5 or Types.PNG6 or
            Types.ANIMSYS or Types.MPEG or Types.FCTX2 or Types.DECALPROJECTORS or Types.EFFECTPACKAGE or Types.SOUNDENGINE or
            Types.MESHINDEXFILE or Types.MONSTERDATA or Types.BCTGROUP or Types.BCTMESH or Types.MOVEMENTSET or Types.CARS or Types.ROOMANDPORTALSYSTEM or
            Types.FORMATION or Types.CHARACTERCREATOR or Types.BOUNDEDAREACOLLECTIONS or Types.ENVIRONMENTSETTINGS or Types.SKYDOME or Types.PLAYFIELDDESCRIPTIONDATA
                => true,
            _ => false
        };
        if (needsSkip) skip = 3;

        switch (type)
        {
            case Types.STATICAIPOINSEXPORT: dir1 = "xml"; dir2 = "staticaipoinsexport"; ext = ".xml"; enabled = opt.staticaipoinsexport; unknown = false; break;
            case Types.CLIMBINGAREASEXPORT: dir1 = "xml"; dir2 = "climbingareasexport"; ext = ".xml"; enabled = opt.climbingareasexport; unknown = false; break;
            case Types.CONTENTSPAWNDATAEXPORT: dir1 = "xml"; dir2 = "contentspawndataexport"; ext = ".xml"; enabled = opt.contentspawndataexport; unknown = false; break;
            case Types.ACGSPAWNDATAEXPORT: dir1 = "xml"; dir2 = "acgspawndataexport"; ext = ".xml"; enabled = opt.acgspawndataexport; unknown = false; break;
            case Types.NPCSPAWNDATAEXPORT: dir1 = "xml"; dir2 = "npcspawndataexport"; ext = ".xml"; enabled = opt.npcspawndataexport; unknown = false; break;
            case Types.TREASUREDATAEXPORT: dir1 = "xml"; dir2 = "treasuredataexport"; ext = ".xml"; enabled = opt.treasuredataexport; unknown = false; break;
            case Types.SCRYSCRIPTDATAEXPORT: dir1 = "xml"; dir2 = "scryscriptdataexport"; ext = ".xml"; enabled = opt.scryscriptdataexport; unknown = false; break;
            case Types.SCRYSCRIPTDATAEXPORT2: dir1 = "xml"; dir2 = "scryscriptdataexport2"; ext = ".xml"; enabled = opt.scryscriptdataexport2; unknown = false; break;
            case Types.DESTRUCTIBLECLIENTDATAEXPORT: dir1 = "xml"; dir2 = "destructibleclientdataexport"; ext = ".xml"; enabled = opt.destructibleclientdataexport; unknown = false; break;
            case Types.RESURRECTIONPOINTSEXPORT: dir1 = "xml"; dir2 = "resurrectionpointsexport"; ext = ".xml"; enabled = opt.resurrectionpointsexport; unknown = false; break;
            case Types.SIMPLEDYNELDATAEXPORT: dir1 = "xml"; dir2 = "simpledyneldataexport"; ext = ".xml"; enabled = opt.simpledyneldataexport; unknown = false; break;
            case Types.NOTEPADDATAEXPORT: dir1 = "xml"; dir2 = "notepaddataexport"; ext = ".xml"; enabled = opt.notepaddataexport; unknown = false; break;
            case Types.CLIMBINGDYNELDATAEXPORT: dir1 = "xml"; dir2 = "climbingdyneldataexport"; ext = ".xml"; enabled = opt.climbingdyneldataexport; unknown = false; break;
            case Types.OCEANVOLUMESROOTNODEEXPORT: dir1 = "xml"; dir2 = "oceanvolumesrootnodeexport"; ext = ".xml"; enabled = opt.oceanvolumesrootnodeexport; unknown = false; break;
            case Types.VOLUMETRICFOGSROOTNODEEXPORT: dir1 = "xml"; dir2 = "volumetricfogsrootnodeexport"; ext = ".xml"; enabled = opt.volumetricfogsrootnodeexport; unknown = false; break;
            case Types.PATHFINDINGAREASROOTNODEEXPORT: dir1 = "xml"; dir2 = "pathfindingareasrootnodeexport"; ext = ".xml"; enabled = opt.pathfindingareasrootnodeexport; unknown = false; break;
            case Types.DOORDYNELDATAEXPORT: dir1 = "xml"; dir2 = "doordyneldataexport"; ext = ".xml"; enabled = opt.doordyneldataexport; unknown = false; break;

            case Types.TEXTSCRIPT: dir1 = "xml"; dir2 = "textscript"; ext = ".xml"; enabled = opt.textscript; unknown = false; break;
            case Types.SCRIPTGROUP3: dir1 = "xml"; dir2 = "scriptgroup3"; ext = ".xml"; enabled = opt.scriptgroup; unknown = false; break;
            case Types.SCRIPTGROUP2: dir1 = "xml"; dir2 = "scriptgroup2"; ext = ".xml"; enabled = opt.scriptgroup; unknown = false; break;
            case Types.COLLECTIONLIBRARY: dir1 = "xml"; dir2 = "collectionlibrary"; ext = ".xml"; enabled = opt.collectionlibrary; unknown = false; break;
            case Types.STATICAIPOINTS2: dir1 = "xml"; dir2 = "staticapoints2"; ext = ".xml"; enabled = opt.staticapoints2; unknown = false; break;
            case Types.RIVERS: dir1 = "xml"; dir2 = "rivers"; ext = ".xml"; enabled = opt.rivers; unknown = false; break;
            case Types.PATROLS: dir1 = "xml"; dir2 = "patrols"; ext = ".xml"; enabled = opt.patrols; unknown = false; break;
            case Types.BOUNDEDAREAS: dir1 = "xml"; dir2 = "boundedareas"; ext = ".xml"; enabled = opt.boundedareas; unknown = false; break;
            case Types.STATICAIPOINTS: dir1 = "xml"; dir2 = "staticaipoints"; ext = ".xml"; enabled = opt.staticaipoints; unknown = false; break;

            case Types.PNG: dir1 = "png"; dir2 = "png"; ext = ".png"; enabled = opt.exportPNG; unknown = false; break;
            case Types.PNG2: dir1 = "png"; dir2 = "png2"; ext = ".png"; enabled = opt.exportPNG2; unknown = false; break;
            case Types.PNG3: dir1 = "png"; dir2 = "png3"; ext = ".png"; enabled = opt.exportPNG3; unknown = false; break;
            case Types.PNG4: dir1 = "png"; dir2 = "png4"; ext = ".png"; enabled = opt.exportPNG4; unknown = false; break;
            case Types.PNG5: dir1 = "png"; dir2 = "png5"; ext = ".png"; enabled = opt.exportPNG5; unknown = false; break;
            case Types.PNG6: dir1 = "png"; dir2 = "png6"; ext = ".png"; enabled = opt.exportPNG6; unknown = false; break;

            case Types.SCRIPTGROUP: dir1 = "xml"; dir2 = "scriptgroup"; ext = ".xml"; enabled = opt.scriptgroup; unknown = false; break;
            case Types.ANIMSYS: dir1 = "xml"; dir2 = "animsys"; ext = ".xml"; enabled = opt.animsys; unknown = false; break;
            case Types.PHYSX30COLLECTION: dir1 = "xml"; dir2 = "physx30collection"; ext = ".xml"; enabled = opt.physx30collection; unknown = false; break;

            case Types.OGG1: dir1 = "ogg"; dir2 = "sfx"; ext = ".ogg"; enabled = opt.ogg1; unknown = false; break;
            case Types.OGG3: dir1 = "ogg"; dir2 = "music"; ext = ".ogg"; enabled = opt.ogg3; unknown = false; break;
            case Types.MPEG: dir1 = "mpeg"; dir2 = "mpeg"; ext = ".mpeg"; enabled = opt.mpeg; unknown = false; break;
            case Types.JPEG: dir1 = "jpeg"; dir2 = "jpeg"; ext = ".jpg"; enabled = opt.jpeg; unknown = false; break;

            case Types.FCTX1: dir1 = "fctx"; dir2 = "fctx1"; ext = ".fctx"; enabled = opt.fctx1; unknown = false; break;
            case Types.FCTX2: dir1 = "fctx"; dir2 = "fctx2"; ext = ".fctx"; enabled = opt.fctx2; unknown = false; break;
            case Types.FCTX3: dir1 = "fctx"; dir2 = "fctx3"; ext = ".fctx"; enabled = opt.fctx3; unknown = false; break;
            case Types.FCTX4: dir1 = "fctx"; dir2 = "fctx4"; ext = ".fctx"; enabled = opt.fctx4; unknown = false; break;
            case Types.FCTX5: dir1 = "fctx"; dir2 = "fctx5"; ext = ".fctx"; enabled = opt.fctx5; unknown = false; break;

            case Types.DECALPROJECTORS: dir1 = "xml"; dir2 = "decalprojectors"; ext = ".xml"; enabled = opt.decalprojectors; unknown = false; break;
            case Types.EFFECTPACKAGE: dir1 = "xml"; dir2 = "effectpackage"; ext = ".xml"; enabled = opt.effectpackage; unknown = false; break;
            case Types.SOUNDENGINE: dir1 = "xml"; dir2 = "soundengine"; ext = ".xml"; enabled = opt.soundengine; unknown = false; break;
            case Types.MESHINDEXFILE: dir1 = "xml"; dir2 = "meshindexfile"; ext = ".xml"; enabled = opt.meshindexfile; unknown = false; break;
            case Types.TIFF: dir1 = "tiff"; dir2 = "tiff"; ext = ".tiff"; enabled = opt.tiff; unknown = false; break;
            case Types.MONSTERDATA: dir1 = "xml"; dir2 = "monsterdata"; ext = ".xml"; enabled = opt.monsterdata; unknown = false; break;
            case Types.BCTGROUP: dir1 = "xml"; dir2 = "bctgroup"; ext = ".xml"; enabled = opt.bctgroup; unknown = false; break;
            case Types.BCTMESH: dir1 = "xml"; dir2 = "bctmesh"; ext = ".xml"; enabled = opt.bctmesh; unknown = false; break;
            case Types.MOVEMENTSET: dir1 = "xml"; dir2 = "movementset"; ext = ".xml"; enabled = opt.movementset; unknown = false; break;
            case Types.CARS: dir1 = "xml"; dir2 = "cars"; ext = ".xml"; enabled = opt.cars; unknown = false; break;
            case Types.LUAARCHIVE: dir1 = "archive"; dir2 = "lua"; ext = ".dat"; enabled = opt.luaarchive; unknown = false; break;
            case Types.ROOMANDPORTALSYSTEM: dir1 = "xml"; dir2 = "roomandportalsystem"; ext = ".xml"; enabled = opt.roomandportalsystem; unknown = false; break;
            case Types.FORMATION: dir1 = "xml"; dir2 = "formation"; ext = ".xml"; enabled = opt.formation; unknown = false; break;
            case Types.CHARACTERCREATOR: dir1 = "xml"; dir2 = "charactercreator"; ext = ".xml"; enabled = opt.charactercreator; unknown = false; break;
            case Types.BOUNDEDAREACOLLECTIONS: dir1 = "xml"; dir2 = "boundedareacollections"; ext = ".xml"; enabled = opt.boundedareacollections; unknown = false; break;
            case Types.ENVIRONMENTSETTINGS: dir1 = "xml"; dir2 = "environmentsettings"; ext = ".xml"; enabled = opt.environmentsettings; unknown = false; break;
            case Types.SKYDOME: dir1 = "xml"; dir2 = "skydome"; ext = ".xml"; enabled = opt.skydome; unknown = false; break;
            case Types.LIP: dir1 = "ogg"; dir2 = "lip"; ext = ".lip"; enabled = opt.lip; unknown = false; break;
            case Types.PLAYFIELDDESCRIPTIONDATA: dir1 = "xml"; dir2 = "playfielddescriptiondata"; ext = ".xml"; enabled = opt.playfielddescriptiondata; unknown = false; break;
        }

        return new TypeInfo(dir1, dir2, ext, skip, enabled, unknown);
    }
}
