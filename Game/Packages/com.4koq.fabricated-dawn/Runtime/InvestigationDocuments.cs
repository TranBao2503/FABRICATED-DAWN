using System;
using UnityEngine;

namespace FabricatedDawn
{
    [Serializable]
    public sealed class InvestigationDocuments
    {
        public InvestigationDocument[] pages = Array.Empty<InvestigationDocument>();
        public InvestigationOpenQuestion[] questions = Array.Empty<InvestigationOpenQuestion>();

        public InvestigationDocument Page(string id) => string.IsNullOrEmpty(id)
            ? null : Array.Find(pages, page => page.id == id);

        public static InvestigationDocuments Read(TextAsset source) => source == null
            ? null : JsonUtility.FromJson<InvestigationDocuments>(source.text);
    }

    [Serializable]
    public sealed class InvestigationDocument
    {
        public string id;
        public string heading;
        public string script;
        public string inventoryItem;
        public string body;
        public string[] transcript = Array.Empty<string>();
        public int intendedSeconds;
    }

    [Serializable]
    public sealed class InvestigationOpenQuestion
    {
        public int chapter;
        public string question;
        public string recorded;
        public string afterClue;
        public string afterPuzzle;
        public string resolvedByClue;
        public string resolvedByPuzzle;
    }
}
