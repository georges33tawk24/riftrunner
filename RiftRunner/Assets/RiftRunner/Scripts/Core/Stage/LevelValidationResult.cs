using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace RiftRunner.Stage
{
public sealed class LevelValidationResult
{
    private readonly ReadOnlyCollection<string> errorCodes;

    internal LevelValidationResult(IList<string> errorCodes)
    {
        if (errorCodes == null)
        {
            throw new ArgumentNullException(nameof(errorCodes));
        }

        var copiedCodes = new List<string>(errorCodes.Count);
        var uniqueCodes = new HashSet<string>(StringComparer.Ordinal);
        for (int index = 0; index < errorCodes.Count; index++)
        {
            string errorCode = errorCodes[index];
            if (string.IsNullOrWhiteSpace(errorCode))
            {
                throw new ArgumentException("Error codes must be non-empty.", nameof(errorCodes));
            }

            if (!uniqueCodes.Add(errorCode))
            {
                throw new ArgumentException("Error codes must be unique.", nameof(errorCodes));
            }

            copiedCodes.Add(errorCode);
        }

        this.errorCodes = new ReadOnlyCollection<string>(copiedCodes);
    }

    public bool IsValid
    {
        get { return errorCodes.Count == 0; }
    }

    public IReadOnlyList<string> ErrorCodes
    {
        get { return errorCodes; }
    }

    public bool HasError(string errorCode)
    {
        if (string.IsNullOrWhiteSpace(errorCode))
        {
            throw new ArgumentException("Error codes must be non-empty.", nameof(errorCode));
        }

        for (int index = 0; index < errorCodes.Count; index++)
        {
            if (string.Equals(errorCodes[index], errorCode, StringComparison.Ordinal))
            {
                return true;
            }
        }

        return false;
    }
}
}
