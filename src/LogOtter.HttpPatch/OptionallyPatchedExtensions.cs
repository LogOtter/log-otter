namespace LogOtter.HttpPatch;

public static class OptionallyPatchedExtensions
{
    extension<TRequest>(OptionallyPatched<TRequest> optionallyPatched)
    {
        public bool IsIncludedInPatchAndDifferentFrom(TRequest value,
            IEqualityComparer<TRequest>? equalityComparer = null
        )
        {
            if (!optionallyPatched.IsIncludedInPatch)
            {
                return false;
            }

            var comparer = equalityComparer ?? EqualityComparer<TRequest>.Default;

            return !comparer.Equals(optionallyPatched.Value, value);
        }

        public bool IsIncludedInPatchAndDifferentFrom<TValue>(TValue value,
            Func<TRequest, TValue> valueSelector,
            IEqualityComparer<TValue>? equalityComparer = null
        )
        {
            if (!optionallyPatched.IsIncludedInPatch)
            {
                return false;
            }

            var comparerValue = valueSelector(optionallyPatched.Value!);

            var comparer = equalityComparer ?? EqualityComparer<TValue>.Default;

            return !comparer.Equals(comparerValue, value);
        }

        public TRequest GetValueIfIncludedOrDefault(TRequest defaultValue)
        {
            return optionallyPatched.IsIncludedInPatch ? optionallyPatched.Value! : defaultValue;
        }

        public TValue GetValueIfIncludedOrDefault<TValue>(TValue defaultValue,
            Func<TRequest, TValue> valueSelector
        )
        {
            return optionallyPatched.IsIncludedInPatch ? valueSelector(optionallyPatched.Value!) : defaultValue;
        }
    }
}
