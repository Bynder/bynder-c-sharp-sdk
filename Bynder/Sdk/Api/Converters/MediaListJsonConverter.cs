// Copyright (c) Bynder. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

namespace Bynder.Sdk.Api.Converters
{
    /// <summary>
    /// Class used during Json deserialization of the media list. The API returns an object with the media items under "media"
    /// when total=1 or count=1 is sent, and a bare array of media items otherwise. A bare array is read as the media items.
    /// </summary>
    /// <typeparam name="T">model of the media list, with the media items under "media"</typeparam>
    internal class MediaListJsonConverter<T> : JsonConverter<T> where T : new()
    {
        /// <summary>
        /// The converter only reads.
        /// </summary>
        public override bool CanWrite { get { return false; } }

        /// <summary>
        /// Converts the media list object or a bare array of media items to the model.
        /// </summary>
        /// <param name="reader">reader to get the value</param>
        /// <param name="objectType">type we want to convert to</param>
        /// <param name="existingValue">existing value</param>
        /// <param name="hasExistingValue">whether there is an existing value</param>
        /// <param name="serializer">json serializer</param>
        /// <returns>the model, with null counts when a bare array was returned</returns>
        public override T ReadJson(JsonReader reader, Type objectType, T existingValue, bool hasExistingValue, JsonSerializer serializer)
        {
            var token = JToken.Load(reader);
            if (token.Type == JTokenType.Null)
            {
                return default;
            }

            var mediaList = token.Type == JTokenType.Array
                ? new JObject { ["media"] = token }
                : token;

            var result = new T();
            serializer.Populate(mediaList.CreateReader(), result);

            return result;
        }

        /// <summary>
        /// Converts value to json
        /// </summary>
        /// <param name="writer">json writer</param>
        /// <param name="value">value to serialize</param>
        /// <param name="serializer">json serializer</param>
        public override void WriteJson(JsonWriter writer, T value, JsonSerializer serializer)
        {
            // Not implemented. Only used to deserialize
        }
    }
}
