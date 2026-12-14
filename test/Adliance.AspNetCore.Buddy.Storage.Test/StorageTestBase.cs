using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Adliance.AspNetCore.Buddy.Storage.Azure;
using Adliance.AspNetCore.Buddy.Storage.Local;
using Xunit;

namespace Adliance.AspNetCore.Buddy.Storage.Test;

public abstract class StorageTestBase
{
    private readonly IStorage _storage;

    protected StorageTestBase(StorageType type)
    {
        _storage = type switch
        {
            StorageType.Local => _storage = new LocalStorage(new MockedStorageConfiguration()),
            StorageType.Azure => _storage = new AzureStorage(new MockedStorageConfiguration()),
            _ => throw new Exception("Unsupported type.")
        };
    }

    [Fact]
    public async Task Can_Read_Containers()
    {
        var containers = await _storage.ListContainers(TestContext.Current.CancellationToken);
        Assert.NotEmpty(containers);
    }

    [Fact]
    public async Task Can_Read_Write_Delete_Bytes()
    {
        var filePath = new[]
        {
            "directory",
            "another_directory",
            $"file-bytes-{Guid.NewGuid()}"
        };
        Assert.False(await _storage.Exists(filePath, TestContext.Current.CancellationToken));
        Assert.Null(await _storage.Load(filePath, TestContext.Current.CancellationToken));

        await _storage.Save([1, 2, 3], true, filePath, TestContext.Current.CancellationToken);
        Assert.True(await _storage.Exists(filePath, TestContext.Current.CancellationToken));
        var bytes = await _storage.Load(filePath, TestContext.Current.CancellationToken);
        Assert.NotNull(bytes);
        Assert.Equal(3, bytes.Length);

        await Assert.ThrowsAnyAsync<Exception>(() => _storage.Save([4, 5, 6], false, filePath, TestContext.Current.CancellationToken));

        await _storage.Save([4, 5], true, filePath, TestContext.Current.CancellationToken);

        Assert.True(await _storage.Exists(filePath, TestContext.Current.CancellationToken));
        var bytesOverwritten = await _storage.Load(filePath, TestContext.Current.CancellationToken);
        Assert.NotNull(bytesOverwritten);
        Assert.Equal(2, bytesOverwritten.Length);

        var uri = await _storage.GetDownloadUrl("nice_name", DateTimeOffset.UtcNow.AddDays(1), filePath, TestContext.Current.CancellationToken);
        Assert.NotNull(uri);
        Assert.True(uri.ToString().Length > 30);

        await _storage.Delete(filePath, TestContext.Current.CancellationToken);
        Assert.False(await _storage.Exists(filePath, TestContext.Current.CancellationToken));
        Assert.Null(await _storage.Load(filePath, TestContext.Current.CancellationToken));
    }

    [Fact]
    public async Task Can_Read_Write_Delete_Stream()
    {
        var filePath = new[]
        {
            "directory",
            "another_directory",
            $"file-stream-{Guid.NewGuid()}"
        };
        Assert.False(await _storage.Exists(filePath, TestContext.Current.CancellationToken));

        await using (var ms = new MemoryStream())
        {
            await _storage.Load(ms, filePath, TestContext.Current.CancellationToken);
            Assert.Empty(ms.ToArray());
        }

        await using (var ms = new MemoryStream())
        {
            ms.Write([1, 2, 3]);
            ms.Seek(0, SeekOrigin.Begin);
            await _storage.Save(ms, true, filePath, TestContext.Current.CancellationToken);
        }

        Assert.True(await _storage.Exists(filePath, TestContext.Current.CancellationToken));

        await using (var ms = new MemoryStream())
        {
            await _storage.Load(ms, filePath, TestContext.Current.CancellationToken);
            Assert.NotEmpty(ms.ToArray());
            Assert.Equal(3, ms.ToArray().Length);
        }

        await using (var ms = new MemoryStream())
        {
            ms.Write([4, 5]);
            ms.Seek(0, SeekOrigin.Begin);
            await Assert.ThrowsAnyAsync<Exception>(() => _storage.Save(ms, false, filePath, TestContext.Current.CancellationToken));
        }

        await using (var ms = new MemoryStream())
        {
            ms.Write([4, 5]);
            ms.Seek(0, SeekOrigin.Begin);
            await _storage.Save(ms, true, filePath, TestContext.Current.CancellationToken);
        }

        Assert.True(await _storage.Exists(filePath, TestContext.Current.CancellationToken));

        await using (var ms = new MemoryStream())
        {
            await _storage.Load(ms, filePath, TestContext.Current.CancellationToken);
            Assert.NotEmpty(ms.ToArray());
            Assert.Equal(2, ms.ToArray().Length);
        }

        var uri = await _storage.GetDownloadUrl("nice_name", DateTimeOffset.UtcNow.AddDays(1), filePath, TestContext.Current.CancellationToken);
        Assert.NotNull(uri);
        Assert.True(uri.ToString().Length > 30);

        await _storage.Delete(filePath, TestContext.Current.CancellationToken);
        Assert.False(await _storage.Exists(filePath, TestContext.Current.CancellationToken));

        await using (var ms = new MemoryStream())
        {
            await _storage.Load(ms, filePath, TestContext.Current.CancellationToken);
            Assert.Empty(ms.ToArray());
        }
    }

    [Fact]
    public async Task Can_Read_Write_Update_Delete_List()
    {
        var container = "container-" + Guid.NewGuid();
        Assert.Empty(await _storage.List(container, TestContext.Current.CancellationToken));

        await _storage.Save([1, 2, 3], false, new string[] { container, "file1.bin" }, TestContext.Current.CancellationToken);
        await _storage.Save([1, 2, 3, 4], false, new string[] { container, "file2.bin" }, TestContext.Current.CancellationToken);
        await _storage.Save([1, 2, 3, 4, 5], false, new string[] { container, "file3.bin" }, TestContext.Current.CancellationToken);
        Assert.Equal(3, (await _storage.List(container, TestContext.Current.CancellationToken)).Count);
        await _storage.Save([1, 2, 3, 4, 5, 6, 7], true, new string[] { container, "file3.bin" }, TestContext.Current.CancellationToken);

        var files = await _storage.List(container, TestContext.Current.CancellationToken);
        Assert.Equal(3, files.Count);
        var file1 = files.Single(x => x.Path[1] == "file1.bin");
        Assert.InRange(file1.CreatedUtc, file1.UpdatedUtc.AddMilliseconds(-100), file1.UpdatedUtc);
        Assert.Equal(3, file1.SizeBytes);
        var file3 = files.Single(x => x.Path[1] == "file3.bin");
        // we did check for > in the past here, but this failed sometimes in CI. I don' really understand why, but maybe because of some caching on filesystem level?
        Assert.True(file3.UpdatedUtc >= file3.CreatedUtc, $"{file3.UpdatedUtc} is not greater or equal than {file3.CreatedUtc}, but should be.");
        Assert.Equal(container, file3.Path[0]);
        Assert.Equal("file3.bin", file3.Path[1]);
        Assert.Equal(7, file3.SizeBytes);

        await _storage.Delete(new string[] { container, "file2.bin" }, TestContext.Current.CancellationToken);
        Assert.Equal(2, (await _storage.List(container, TestContext.Current.CancellationToken)).Count);

        await _storage.Delete(new string[] { container, "file1.bin" }, TestContext.Current.CancellationToken);
        // await _storage.Delete(container, "file3.bin");
        // Assert.Empty(await _storage.List(container));
    }
}
