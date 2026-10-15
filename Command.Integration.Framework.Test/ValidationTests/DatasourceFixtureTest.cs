// Copyright (c) Yishak T. Lemmi. 
//
// Licensed under the Apache License, Version 2.0 (the "License")
// you may not use this file except in compliance with the License.
// You may obtain a copy of the License at
//
// http://www.apache.org/licenses/LICENSE-2.0
//
// Unless required by applicable law or agreed to in writing, software
// distributed under the License is distributed on an "AS IS" BASIS,
// WITHOUT WARRANTIES OR CONDITIONS OF ANY KIND, either express or implied.
// See the License for the specific language governing permissions and
// limitations under the License.
//

using System.Text.Json;

namespace MvalidationTest.ValidationTests
{
    [Collection(nameof(TestDatasourceCollection))]
    public class DatasourceFixtureTest
    {
        public static TestDatasourceFixture Datasource => new TestDatasourceFixture();

        [Theory]
        [MemberData(nameof(Datasource))]
        public void MatchTestDataWithFile(SampleProfile testData)
        {
            //Set test data
            FileInfo fileInfo = new FileInfo($"{Environment.CurrentDirectory}\\test_data.json");
            Assert.True(fileInfo.Exists);

            var jsonString = fileInfo.OpenText().ReadToEnd();
            var dataFromFile = JsonSerializer.Deserialize<List<SampleProfile>>(jsonString);
            Assert.NotNull(dataFromFile);
            Assert.Equal(TestDatasourceFixture.SAMPLE_SIZE, dataFromFile.Count);

            var testDataInFile = dataFromFile.FirstOrDefault(d => SampleProfileComparer
                .Default.Compare(d, testData) == 0);
            Assert.NotNull(testDataInFile);
        }
    }
}
