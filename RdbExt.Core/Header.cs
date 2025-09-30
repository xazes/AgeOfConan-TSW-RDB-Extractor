namespace RdbExt.Core;

public readonly record struct Header(
    string Magic,
    uint Version,
    uint Hash1,
    uint Hash2,
    uint Hash3,
    uint Hash4,
    uint RecordCount
);
