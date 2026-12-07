// Copyright (c) Bynder. All rights reserved.
// Licensed under the MIT License. See LICENSE file in the project root for full license information.

using Bynder.Sdk.Model;
using Newtonsoft.Json;
using Xunit;

namespace Bynder.Test.Model
{
    public class MediaWithCountTest
    {
        [Fact]
        public void ObjectIsReadWithItemsAndCounts()
        {
            var mediaWithCount = JsonConvert.DeserializeObject<MediaWithCount>("{\"media\":[{\"id\":\"mediaId\"}],\"count\":{\"total\":240}}");

            Assert.Equal(240L, mediaWithCount.Counts.Total);
            Assert.Equal("mediaId", Assert.Single(mediaWithCount.Items).Id);
        }

        [Fact]
        public void BareArrayIsReadAsItemsWithoutCounts()
        {
            var mediaWithCount = JsonConvert.DeserializeObject<MediaWithCount>("[{\"id\":\"mediaId\"}]");

            Assert.Null(mediaWithCount.Counts);
            Assert.Equal("mediaId", Assert.Single(mediaWithCount.Items).Id);
        }

        [Fact]
        public void EmptyBareArrayIsReadAsEmptyItems()
        {
            var mediaWithCount = JsonConvert.DeserializeObject<MediaWithCount>("[]");

            Assert.Null(mediaWithCount.Counts);
            Assert.Empty(mediaWithCount.Items);
        }
    }
}
