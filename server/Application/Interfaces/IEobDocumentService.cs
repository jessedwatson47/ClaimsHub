using server.Entities;
using server.Result;

namespace server.Interfaces;

public interface IEobDocumentService
{
    byte[] GenerateEobPdf(AdjudicationResult result, Scenario scenario);
}