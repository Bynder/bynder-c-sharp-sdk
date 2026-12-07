// Copyright (c) Bynder. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using System.Linq;
using Bynder.Sdk.Model;
using Newtonsoft.Json;
using Xunit;

namespace Bynder.Test.Model
{
    public class MediaWithTotalTest
    {
        [Fact]
        public void TotalCountAboveIntMaxValueIsRead()
        {
            var mediaWithTotal = JsonConvert.DeserializeObject<MediaWithTotal>("{\"media\":[{\"id\":\"mediaId\"}],\"total\":{\"count\":3000000000}}");

            Assert.Equal(3000000000L, mediaWithTotal.Total.Count);
            Assert.Equal("mediaId", Assert.Single(mediaWithTotal.Items).Id);
        }

        [Fact]
        public void TotalIsNullWhenNotReturned()
        {
            var mediaWithTotal = JsonConvert.DeserializeObject<MediaWithTotal>("{\"media\":[]}");

            Assert.Null(mediaWithTotal.Total);
            Assert.Empty(mediaWithTotal.Items);
        }

        [Fact]
        public void BareArrayIsReadAsItemsWithoutTotal()
        {
            var mediaWithTotal = JsonConvert.DeserializeObject<MediaWithTotal>("[{\"id\":\"firstMediaId\"},{\"id\":\"secondMediaId\"}]");

            Assert.Null(mediaWithTotal.Total);
            Assert.Equal(new[] { "firstMediaId", "secondMediaId" },mediaWithTotal.Items.Select(media => media.Id));
        }

        [Fact]
        public void BareArrayKeepsTheSerializerSettings()
        {
            var settings = new JsonSerializerSettings
            {
                NullValueHandling = NullValueHandling.Ignore
            };

            var mediaWithTotal = JsonConvert.DeserializeObject<MediaWithTotal>("[{\"id\":\"mediaId\",\"height\":null}]", settings);

            Assert.Equal(0, Assert.Single(mediaWithTotal.Items).Height);
        }

        [Fact]
        public void EmptyBareArrayIsReadAsEmptyItems()
        {
            var mediaWithTotal = JsonConvert.DeserializeObject<MediaWithTotal>("[]");

            Assert.Null(mediaWithTotal.Total);
            Assert.Empty(mediaWithTotal.Items);
        }

        [Fact]
        public void NullIsReadAsNull()
        {
            var mediaWithTotal = JsonConvert.DeserializeObject<MediaWithTotal>("null");

            Assert.Null(mediaWithTotal);
        }
    }
}
