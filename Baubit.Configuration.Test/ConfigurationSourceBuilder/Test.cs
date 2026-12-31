using Baubit.Configuration.Traceability;
using Microsoft.Extensions.Configuration;

namespace Baubit.Configuration.Test.ConfigurationSourceBuilder
{
    public class Test
    {
        #region CreateNew Tests
        
        [Fact]
        public void CreateNew_ShouldReturnSuccessResult()
        {
            // Act
            var result = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Unwrap());
        }

        [Fact]
        public void CreateNew_ShouldReturnNewInstance()
        {
            // Act
            var result1 = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew();
            var result2 = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew();

            // Assert
            Assert.NotSame(result1.Unwrap(), result2.Unwrap());
        }

        #endregion

        #region BuildEmpty Tests

        [Fact]
        public void BuildEmpty_ShouldReturnSuccessResult()
        {
            // Act
            var result = global::Baubit.Configuration.ConfigurationSourceBuilder.BuildEmpty();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.NotNull(result.Unwrap());
        }

        [Fact]
        public void BuildEmpty_ShouldReturnEmptyConfigurationSource()
        {
            // Act
            var result = global::Baubit.Configuration.ConfigurationSourceBuilder.BuildEmpty();

            // Assert
            Assert.Empty(result.Unwrap().RawJsonStrings);
            Assert.Empty(result.Unwrap().JsonUriStrings);
            Assert.Empty(result.Unwrap().EmbeddedJsonResources);
            Assert.Empty(result.Unwrap().LocalSecrets);
        }

        #endregion

        #region WithRawJsonStrings Tests

        [Fact]
        public void WithRawJsonStrings_ShouldAddSingleJsonString()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var jsonString = "{\"key\":\"value\"}";

            // Act
            var result = builder.WithRawJsonStrings(jsonString)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Unwrap().RawJsonStrings);
            Assert.Contains(jsonString, result.Unwrap().RawJsonStrings);
        }

        [Fact]
        public void WithRawJsonStrings_ShouldAddMultipleJsonStrings()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var jsonString1 = "{\"key1\":\"value1\"}";
            var jsonString2 = "{\"key2\":\"value2\"}";
            var jsonString3 = "{\"key3\":\"value3\"}";

            // Act
            var result = builder.WithRawJsonStrings(jsonString1, jsonString2, jsonString3)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(3, result.Unwrap().RawJsonStrings.Count);
            Assert.Contains(jsonString1, result.Unwrap().RawJsonStrings);
            Assert.Contains(jsonString2, result.Unwrap().RawJsonStrings);
            Assert.Contains(jsonString3, result.Unwrap().RawJsonStrings);
        }

        [Fact]
        public void WithRawJsonStrings_CalledMultipleTimes_ShouldAccumulateValues()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var jsonString1 = "{\"key1\":\"value1\"}";
            var jsonString2 = "{\"key2\":\"value2\"}";

            // Act
            var result = builder.WithRawJsonStrings(jsonString1)
                               .Bind(b => b.WithRawJsonStrings(jsonString2))
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Unwrap().RawJsonStrings.Count);
            Assert.Contains(jsonString1, result.Unwrap().RawJsonStrings);
            Assert.Contains(jsonString2, result.Unwrap().RawJsonStrings);
        }

        [Fact]
        public void WithRawJsonStrings_AfterDispose_ShouldReturnFailure()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            builder.Dispose();

            // Act
            var result = builder.WithRawJsonStrings("{\"key\":\"value\"}");

            // Assert
            Assert.True(result.IsFailed);
            Assert.Contains(result.Reasons, r => r is ConfigurationBuilderDisposed);
        }

        #endregion

        #region WithJsonUriStrings Tests

        [Fact]
        public void WithJsonUriStrings_ShouldAddSingleUri()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var uri = "https://example.com/config.json";

            // Act
            var result = builder.WithJsonUriStrings(uri)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Unwrap().JsonUriStrings);
            Assert.Contains(uri, result.Unwrap().JsonUriStrings);
        }

        [Fact]
        public void WithJsonUriStrings_ShouldAddMultipleUris()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var uri1 = "https://example.com/config1.json";
            var uri2 = "https://example.com/config2.json";
            var uri3 = "file:///path/to/config3.json";

            // Act
            var result = builder.WithJsonUriStrings(uri1, uri2, uri3)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(3, result.Unwrap().JsonUriStrings.Count);
            Assert.Contains(uri1, result.Unwrap().JsonUriStrings);
            Assert.Contains(uri2, result.Unwrap().JsonUriStrings);
            Assert.Contains(uri3, result.Unwrap().JsonUriStrings);
        }

        [Fact]
        public void WithJsonUriStrings_CalledMultipleTimes_ShouldAccumulateValues()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var uri1 = "https://example.com/config1.json";
            var uri2 = "https://example.com/config2.json";

            // Act
            var result = builder.WithJsonUriStrings(uri1)
                               .Bind(b => b.WithJsonUriStrings(uri2))
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Unwrap().JsonUriStrings.Count);
            Assert.Contains(uri1, result.Unwrap().JsonUriStrings);
            Assert.Contains(uri2, result.Unwrap().JsonUriStrings);
        }

        [Fact]
        public void WithJsonUriStrings_AfterDispose_ShouldReturnFailure()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            builder.Dispose();

            // Act
            var result = builder.WithJsonUriStrings("https://example.com/config.json");

            // Assert
            Assert.True(result.IsFailed);
            Assert.Contains(result.Reasons, r => r is ConfigurationBuilderDisposed);
        }

        #endregion

        #region WithEmbeddedJsonResources Tests

        [Fact]
        public void WithEmbeddedJsonResources_ShouldAddSingleResource()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var resource = "MyApp.Config.appsettings.json";

            // Act
            var result = builder.WithEmbeddedJsonResources(resource)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Unwrap().EmbeddedJsonResources);
            Assert.Contains(resource, result.Unwrap().EmbeddedJsonResources);
        }

        [Fact]
        public void WithEmbeddedJsonResources_ShouldAddMultipleResources()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var resource1 = "MyApp.Config.appsettings.json";
            var resource2 = "MyApp.Config.appsettings.dev.json";
            var resource3 = "MyApp.Config.secrets.json";

            // Act
            var result = builder.WithEmbeddedJsonResources(resource1, resource2, resource3)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(3, result.Unwrap().EmbeddedJsonResources.Count);
            Assert.Contains(resource1, result.Unwrap().EmbeddedJsonResources);
            Assert.Contains(resource2, result.Unwrap().EmbeddedJsonResources);
            Assert.Contains(resource3, result.Unwrap().EmbeddedJsonResources);
        }

        [Fact]
        public void WithEmbeddedJsonResources_CalledMultipleTimes_ShouldAccumulateValues()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var resource1 = "MyApp.Config.appsettings.json";
            var resource2 = "MyApp.Config.appsettings.dev.json";

            // Act
            var result = builder.WithEmbeddedJsonResources(resource1)
                               .Bind(b => b.WithEmbeddedJsonResources(resource2))
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Unwrap().EmbeddedJsonResources.Count);
            Assert.Contains(resource1, result.Unwrap().EmbeddedJsonResources);
            Assert.Contains(resource2, result.Unwrap().EmbeddedJsonResources);
        }

        [Fact]
        public void WithEmbeddedJsonResources_AfterDispose_ShouldReturnFailure()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            builder.Dispose();

            // Act
            var result = builder.WithEmbeddedJsonResources("MyApp.Config.appsettings.json");

            // Assert
            Assert.True(result.IsFailed);
            Assert.Contains(result.Reasons, r => r is ConfigurationBuilderDisposed);
        }

        #endregion

        #region WithLocalSecrets Tests

        [Fact]
        public void WithLocalSecrets_ShouldAddSingleSecret()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var secret = "MyApp.Secrets";

            // Act
            var result = builder.WithLocalSecrets(secret)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Unwrap().LocalSecrets);
            Assert.Contains(secret, result.Unwrap().LocalSecrets);
        }

        [Fact]
        public void WithLocalSecrets_ShouldAddMultipleSecrets()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var secret1 = "MyApp.Secrets.Dev";
            var secret2 = "MyApp.Secrets.Prod";
            var secret3 = "MyApp.Secrets.Test";

            // Act
            var result = builder.WithLocalSecrets(secret1, secret2, secret3)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(3, result.Unwrap().LocalSecrets.Count);
            Assert.Contains(secret1, result.Unwrap().LocalSecrets);
            Assert.Contains(secret2, result.Unwrap().LocalSecrets);
            Assert.Contains(secret3, result.Unwrap().LocalSecrets);
        }

        [Fact]
        public void WithLocalSecrets_CalledMultipleTimes_ShouldAccumulateValues()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var secret1 = "MyApp.Secrets.Dev";
            var secret2 = "MyApp.Secrets.Prod";

            // Act
            var result = builder.WithLocalSecrets(secret1)
                               .Bind(b => b.WithLocalSecrets(secret2))
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Unwrap().LocalSecrets.Count);
            Assert.Contains(secret1, result.Unwrap().LocalSecrets);
            Assert.Contains(secret2, result.Unwrap().LocalSecrets);
        }

        [Fact]
        public void WithLocalSecrets_AfterDispose_ShouldReturnFailure()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            builder.Dispose();

            // Act
            var result = builder.WithLocalSecrets("MyApp.Secrets");

            // Assert
            Assert.True(result.IsFailed);
            Assert.Contains(result.Reasons, r => r is ConfigurationBuilderDisposed);
        }

        #endregion

        #region Build Tests

        [Fact]
        public void Build_WithAllConfigurationTypes_ShouldSucceed()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var rawJson = "{\"key\":\"value\"}";
            var uri = "https://example.com/config.json";
            var resource = "MyApp.Config.appsettings.json";
            var secret = "MyApp.Secrets";

            // Act
            var result = builder.WithRawJsonStrings(rawJson)
                               .Bind(b => b.WithJsonUriStrings(uri))
                               .Bind(b => b.WithEmbeddedJsonResources(resource))
                               .Bind(b => b.WithLocalSecrets(secret))
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Unwrap().RawJsonStrings);
            Assert.Single(result.Unwrap().JsonUriStrings);
            Assert.Single(result.Unwrap().EmbeddedJsonResources);
            Assert.Single(result.Unwrap().LocalSecrets);
            Assert.Contains(rawJson, result.Unwrap().RawJsonStrings);
            Assert.Contains(uri, result.Unwrap().JsonUriStrings);
            Assert.Contains(resource, result.Unwrap().EmbeddedJsonResources);
            Assert.Contains(secret, result.Unwrap().LocalSecrets);
        }

        [Fact]
        public void Build_WithNoConfiguration_ShouldReturnEmptyLists()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();

            // Act
            var result = builder.Build();

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Unwrap().RawJsonStrings);
            Assert.Empty(result.Unwrap().JsonUriStrings);
            Assert.Empty(result.Unwrap().EmbeddedJsonResources);
            Assert.Empty(result.Unwrap().LocalSecrets);
        }

        [Fact]
        public void Build_AfterDispose_ShouldReturnFailure()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            builder.Dispose();

            // Act
            var result = builder.Build();

            // Assert
            Assert.True(result.IsFailed);
            Assert.Contains(result.Reasons, r => r is ConfigurationBuilderDisposed);
        }

        [Fact]
        public void Build_ShouldDisposeBuilderAutomatically()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();

            // Act
            var buildResult = builder.Build();
            var secondBuildResult = builder.Build();

            // Assert
            Assert.True(buildResult.IsSuccess);
            Assert.True(secondBuildResult.IsFailed);
            Assert.Contains(secondBuildResult.Reasons, r => r is ConfigurationBuilderDisposed);
        }

        #endregion

        #region Dispose Tests

        [Fact]
        public void Dispose_ShouldAllowMultipleCalls()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();

            // Act & Assert (should not throw)
            builder.Dispose();
            builder.Dispose();
            builder.Dispose();
        }

        [Fact]
        public void Dispose_ShouldPreventFurtherOperations()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            builder.Dispose();

            // Act
            var rawJsonResult = builder.WithRawJsonStrings("{\"key\":\"value\"}");
            var jsonUriResult = builder.WithJsonUriStrings("https://example.com/config.json");
            var embeddedResourceResult = builder.WithEmbeddedJsonResources("MyApp.Config.appsettings.json");
            var localSecretResult = builder.WithLocalSecrets("MyApp.Secrets");
            var buildResult = builder.Build();

            // Assert
            Assert.True(rawJsonResult.IsFailed);
            Assert.True(jsonUriResult.IsFailed);
            Assert.True(embeddedResourceResult.IsFailed);
            Assert.True(localSecretResult.IsFailed);
            Assert.True(buildResult.IsFailed);
        }

        #endregion

        #region Integration Tests

        [Fact]
        public void FluentBuilder_ShouldWorkWithMethodChaining()
        {
            // Arrange & Act
            var result = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew()
                .Bind(b => b.WithRawJsonStrings("{\"key1\":\"value1\"}", "{\"key2\":\"value2\"}"))
                .Bind(b => b.WithJsonUriStrings("https://example.com/config1.json", "https://example.com/config2.json"))
                .Bind(b => b.WithEmbeddedJsonResources("MyApp.Config.appsettings.json"))
                .Bind(b => b.WithLocalSecrets("MyApp.Secrets"))
                .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Unwrap().RawJsonStrings.Count);
            Assert.Equal(2, result.Unwrap().JsonUriStrings.Count);
            Assert.Single(result.Unwrap().EmbeddedJsonResources);
            Assert.Single(result.Unwrap().LocalSecrets);
        }

        [Fact]
        public void Builder_WithEmptyArrays_ShouldSucceed()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();

            // Act
            var result = builder.WithRawJsonStrings()
                               .Bind(b => b.WithJsonUriStrings())
                               .Bind(b => b.WithEmbeddedJsonResources())
                               .Bind(b => b.WithLocalSecrets())
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Empty(result.Unwrap().RawJsonStrings);
            Assert.Empty(result.Unwrap().JsonUriStrings);
            Assert.Empty(result.Unwrap().EmbeddedJsonResources);
            Assert.Empty(result.Unwrap().LocalSecrets);
        }

        [Fact]
        public void Builder_ConfigurationSourceShouldBeIndependent()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var json = "{\"key\":\"value\"}";

            // Act
            var result = builder.WithRawJsonStrings(json)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            
            // Modifying the result should not affect future builds
            result.Unwrap().RawJsonStrings.Add("{\"another\":\"json\"}");
            
            // The built configuration should have its own copy
            Assert.Single(result.Unwrap().RawJsonStrings, s => s == json);
        }

        #endregion

        #region Constants Tests

        [Fact]
        public void ConfigurationSourceSectionKey_ShouldHaveExpectedValue()
        {
            // Act
            var value = global::Baubit.Configuration.ConfigurationSourceBuilder.ConfigurationSourceSectionKey;

            // Assert
            Assert.Equal("configurationSource", value);
        }

        [Fact]
        public void ConfigurationSourceSectionKey_UsedInGetObjectConfigurationSourceSection_ShouldExtractCorrectSection()
        {
            // Arrange
            var config = new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    { global::Baubit.Configuration.ConfigurationSourceBuilder.ConfigurationSourceSectionKey + ":RawJsonStrings:0", "{\"Key\":\"Value\"}" }
                })
                .Build();

            // Act
            var section = config.GetSection(global::Baubit.Configuration.ConfigurationSourceBuilder.ConfigurationSourceSectionKey);

            // Assert
            Assert.True(section.Exists());
            Assert.Equal("{\"Key\":\"Value\"}", section["RawJsonStrings:0"]);
        }

        #endregion

        #region WithAdditionalConfigurationSources Tests

        [Fact]
        public void WithAdditionalConfigurationSources_WithSingleSource_ShouldMergeAll()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var existingSource = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew()
                .Bind(b => b.WithRawJsonStrings("{\"Key\":\"Value\"}"))
                .Bind(b => b.WithJsonUriStrings("file:///test.json"))
                .Bind(b => b.Build())
                .Unwrap();

            // Act
            var result = builder.WithAdditionalConfigurationSources(existingSource)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Unwrap().RawJsonStrings);
            Assert.Single(result.Unwrap().JsonUriStrings);
            Assert.Contains("{\"Key\":\"Value\"}", result.Unwrap().RawJsonStrings);
            Assert.Contains("file:///test.json", result.Unwrap().JsonUriStrings);
        }

        [Fact]
        public void WithAdditionalConfigurationSources_WithMultipleSources_ShouldMergeAll()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var source1 = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew()
                .Bind(b => b.WithRawJsonStrings("{\"Key1\":\"Value1\"}"))
                .Bind(b => b.Build())
                .Unwrap();
            var source2 = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew()
                .Bind(b => b.WithJsonUriStrings("file:///test.json"))
                .Bind(b => b.Build())
                .Unwrap();

            // Act
            var result = builder.WithAdditionalConfigurationSources(source1, source2)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Unwrap().RawJsonStrings);
            Assert.Single(result.Unwrap().JsonUriStrings);
        }

        [Fact]
        public void WithAdditionalConfigurationSources_WithAllSourceTypes_ShouldMergeEverything()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var existingSource = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew()
                .Bind(b => b.WithRawJsonStrings("{\"Key\":\"Value\"}"))
                .Bind(b => b.WithJsonUriStrings("file:///test.json"))
                .Bind(b => b.WithEmbeddedJsonResources("TestApp;Config.json"))
                .Bind(b => b.WithLocalSecrets("TestSecret"))
                .Bind(b => b.Build())
                .Unwrap();

            // Act
            var result = builder.WithAdditionalConfigurationSources(existingSource)
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Single(result.Unwrap().RawJsonStrings);
            Assert.Single(result.Unwrap().JsonUriStrings);
            Assert.Single(result.Unwrap().EmbeddedJsonResources);
            Assert.Single(result.Unwrap().LocalSecrets);
        }

        [Fact]
        public void WithAdditionalConfigurationSources_CombinedWithOtherMethods_ShouldAccumulate()
        {
            // Arrange
            var builder = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew().Unwrap();
            var existingSource = global::Baubit.Configuration.ConfigurationSourceBuilder.CreateNew()
                .Bind(b => b.WithRawJsonStrings("{\"Key1\":\"Value1\"}"))
                .Bind(b => b.Build())
                .Unwrap();

            // Act
            var result = builder.WithRawJsonStrings("{\"Key2\":\"Value2\"}")
                               .Bind(b => b.WithAdditionalConfigurationSources(existingSource))
                               .Bind(b => b.Build());

            // Assert
            Assert.True(result.IsSuccess);
            Assert.Equal(2, result.Unwrap().RawJsonStrings.Count);
            Assert.Contains("{\"Key1\":\"Value1\"}", result.Unwrap().RawJsonStrings);
            Assert.Contains("{\"Key2\":\"Value2\"}", result.Unwrap().RawJsonStrings);
        }

        #endregion
    }
}
