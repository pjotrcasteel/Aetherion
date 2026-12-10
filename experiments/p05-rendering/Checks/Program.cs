using Aetherion.Experiments.Rendering;
using System.Runtime.InteropServices;
using System.Text.Json;

static void Require(bool condition, string description)
{
    if (!condition)
    {
        throw new InvalidOperationException(description);
    }
    Console.WriteLine("PASS " + description);
}

var cube = VoxelScene.Canonical(false);
var overlap = VoxelScene.Canonical();
Require(cube.VoxelCount == 1 && cube.FaceCount == 3, "one cube: three camera-facing exposed faces");
Require(VoxelScene.Adjacent().FaceCount == 5, "adjacent cells: hidden shared face omitted");
Require(overlap.VoxelCount == 2 && overlap.FaceCount == 6, "occlusion fixture preserves both occupied cells");
var camera = overlap.Fit(390, 740, true);
var near = camera.Project(1, 1, 1);
var far = camera.Project(0, 0, 0);
Require(near.X == far.X && near.Y == far.Y && near.Depth < far.Depth, "coincident projection has distinct depth");
var target = camera.Project(4, 7, 0);
var intent = camera.Ground(target.X, target.Y);
Require(intent.X == 4 && intent.Y == 7, "ground inverse mapping");
var moved = camera.Pan(12, -9).Project(4, 7, 0);
Require(moved.X == target.X + 12 && moved.Y == target.Y - 9, "camera pan changes presentation only");
var original = overlap.Build(camera);
Require(original.Bytes.Length == 6 * 6 * 6 * sizeof(float), "packed geometry length");
Require(original.GeometryDigest == overlap.Build(camera).GeometryDigest, "deterministic geometry");
var reversed = overlap.Build(camera, reverseFaces: true);
Require(reversed.WorldDigest == original.WorldDigest && reversed.GeometryDigest != original.GeometryDigest, "reverse submission preserves world");
for (var index = 0; index < original.FaceCount; index++)
{
    Require(original.Bytes.AsSpan(index * 144, 144).SequenceEqual(
        reversed.Bytes.AsSpan((original.FaceCount - 1 - index) * 144, 144)), $"identical reversed face {index}");
}
var shifted = overlap.Build(camera.Pan(12, -9));
Require(shifted.WorldDigest == original.WorldDigest && shifted.GeometryDigest != original.GeometryDigest, "immutable world during camera movement");
var values = MemoryMarshal.Cast<byte, float>(original.Bytes.AsSpan());
Require(values.ToArray().All(float.IsFinite), "finite vertex attributes");
Require(values[3] == 171 && values[4] == 131 && values[5] == 64, "far face material shade");
var reports = new List<object>();
foreach (var size in new[] { 32, 100, 224 })
{
    var scene = VoxelScene.Forest(size);
    var geometry = scene.Build(scene.Fit(390, 740, false));
    Require(scene.VoxelCount >= size * size && geometry.FaceCount >= size * size, $"occupied floor and faces: {size}");
    Require(geometry.Bytes.Length == geometry.FaceCount * 144, $"packed face count: {size}");
    Require(scene.WorldDigest == VoxelScene.Forest(size).WorldDigest, $"reproducible world: {size}");
    reports.Add(new { size, geometry.FaceCount, geometry.VoxelCount, geometry.WorldDigest, geometry.GeometryDigest, geometry.PreparationMs });
}
Console.WriteLine("REPORT " + JsonSerializer.Serialize(reports));
var clearing = VoxelScene.Clearing();
var view = clearing.VisualCamera(390, 740);
var visual = clearing.BuildVisual(view);
Require(clearing.Size == 224 && clearing.VoxelCount > 224 * 224, "larger visual forest real volumetric occupancy");
Require(clearing.TreeCount == 18 && clearing.VegetationCount > 50 &&
    clearing.SpriteCount == clearing.TreeCount + clearing.VegetationCount + 1, "trees, vegetation and mage represented separately");
Require(clearing.VoxelCount < 55000, "tree canopies, vegetation and mage are not terrain voxels");
Require(clearing.DecorationStoneOverlapCount() == 0, "all vegetation clears stone footprints and projected silhouettes");
Require(clearing.TrailStoneOverlapCount()==0, "all ordinary grove rock and ruin voxels clear protected trail");
Require(!VoxelScene.TrailAllowsStone(new Cell(141,127,3)) && !VoxelScene.TrailAllowsStone(new Cell(87,101,3)), "former obstructing rock positions rejected");
Require(VoxelScene.TrailAllowsStone(new Cell(84,108,3)) && VoxelScene.TrailAllowsStone(new Cell(155,125,3)), "relocated rock positions outside protected trail");
Require(clearing.ContainsVoxel(new Cell(84,108,3)) && clearing.ContainsVoxel(new Cell(155,125,3)) &&
    !clearing.ContainsVoxel(new Cell(87,101,3)) && !clearing.ContainsVoxel(new Cell(141,127,3)), "both rocks relocated intact without old obstruction");
Require(Enumerable.Range(1,7).All(z=>clearing.ContainsVoxel(new Cell(84,108,z)) && clearing.ContainsVoxel(new Cell(155,125,z))), "relocated rocks retain full center height");
var bush = VoxelScene.TreeRegions()[6];
Require(!VoxelScene.DecorationClearsStone(20,20,bush,[new Cell(20,20,1)]), "decoration directly on stone rejected");
Require(!VoxelScene.DecorationClearsStone(20,20,bush,[new Cell(10,10,1)]), "projected stone overlap rejected even beyond footprint clearance");
Require(VoxelScene.DecorationClearsStone(20,20,bush,[new Cell(50,50,1),new Cell(20,20,0)]), "clear ground and distant stone permit decoration");
var trailSamples = Enumerable.Range(0,200).Select(i=>VoxelScene.TrailGrassCoverage(4.5,5.4,i,.5,1)).ToArray();
Require(trailSamples.Min()==0 && trailSamples.Max()>.8, "coherent grass intrusions break the nominal trail edge");
Require(Enumerable.Range(0,200).All(i=>VoxelScene.TrailGrassCoverage(1.8,5.4,i,.5,1)==0), "trail core remains dirt");
Require(Enumerable.Range(0,200).All(i=>VoxelScene.TrailGrassCoverage(10,5.4,i,.5,-1)==1), "outer forest remains grass");
var shade = clearing.GroundShadeTexture();
Require(shade.Length == clearing.Size*clearing.Size && shade.Min() < 200 && shade.Max() == 255, "optional ground shade includes lit and shaded texels");
Require(shade.SequenceEqual(clearing.GroundShadeTexture()), "deterministic presentation shade");
Require(visual.Bytes.Length == (visual.FaceCount + clearing.SpriteCount) * 192, "visual terrain and sprite vertex UV stride");
Require(VoxelScene.Canonical().SpriteCount == 0, "canonical fixture has no sprites");
var atlas = VoxelScene.SpriteTexture();
Require(atlas.Length == VoxelScene.SpriteAtlasWidth * VoxelScene.SpriteAtlasHeight * 4, "sprite atlas RGBA dimensions");
Require(atlas.Where((_,i)=>i%4==3).All(a=>a is 0 or 255), "temporary mage sprite alpha is a binary mask");
var regions = VoxelScene.TreeRegions();
Require(regions.Length == 10 && regions.Distinct().Count() == 10, "six historical trees and four vegetation artwork variants");
Require(regions.Skip(6).All(r=>r.Width<=12 && r.Height<=11) && regions.Skip(7).All(r=>r.Width<=6 && r.Height<=8), "understory proportions remain smaller than mage and trees");
Require(MemoryMarshal.Cast<byte,float>(visual.Bytes.AsSpan()).ToArray().All(float.IsFinite), "finite visual geometry");
Require(regions.All(r => r.SourceX >= 0 && r.SourceY >= 0 && r.SourceX+r.SourceWidth <= (r.SourceAtlas == 0 ? 768 : 1024) &&
    r.SourceY+r.SourceHeight <= (r.SourceAtlas == 0 ? 448 : 833) && r.X >= 0 && r.Y >= 0 && r.X+r.Width <= VoxelScene.SpriteAtlasWidth &&
    r.Y+r.Height <= VoxelScene.SpriteAtlasHeight && r.AnchorX >= 0 && r.AnchorX < r.Width &&
    r.AnchorY >= 0 && r.AnchorY < r.Height), "tree crop and root anchors fit source and prepared atlas");
Require(regions.All(r => Enumerable.Range(r.Y,r.Height).All(y => Enumerable.Range(r.X,r.Width)
    .All(x => atlas[(y*VoxelScene.SpriteAtlasWidth+x)*4+3]==0))), "tree slots are empty before asset preparation");
Require(atlas[(72*VoxelScene.SpriteAtlasWidth+88)*4+3]==255, "temporary mage sprite has opaque artwork");
Require(visual.WorldDigest == clearing.Build(view).WorldDigest, "visual shares authoritative fixture");
Require(visual.GeometryDigest == clearing.BuildVisual(view).GeometryDigest, "visual geometry deterministic");
Require(clearing.WorldDigest == VoxelScene.Clearing().WorldDigest, "visual world deterministic");
Require(clearing.BuildVisual(view.Pan(12, -9)).WorldDigest == visual.WorldDigest, "visual camera does not mutate world");
Require(VoxelScene.MaterialTexture().Length == 64, "four by four RGBA texture");
Require(VoxelScene.FireFrames(view).Length == 8, "eight deterministic effect frames");
Console.WriteLine("VISUAL " + JsonSerializer.Serialize(new { visual.FaceCount, visual.VoxelCount, visual.WorldDigest, visual.GeometryDigest, visual.PreparationMs }));
var damageFixture=VoxelScene.DamageFixture();
Require(damageFixture.TrailStoneOverlapCount()>0 && damageFixture.ContainsVoxel(new Cell(141,127,3)), "historical damage workload remains explicitly isolated from ordinary grove");
var damageView=damageFixture.VisualCamera(390,740);
var referenceImpact=damageFixture.ApplyDemoImpact(false);
var localImpact=damageFixture.ApplyDemoImpact(true);
Require(referenceImpact.Metrics.Removed>0 && referenceImpact.Metrics.Removed==localImpact.Metrics.Removed, "both impact paths remove real individual voxels");
Require(damageFixture.ContainsVoxel(new Cell(132,132,-3)) && !localImpact.Scene.ContainsVoxel(new Cell(132,132,-3)), "deep occupied voxel actually removed");
Require(damageFixture.ContainsVoxel(new Cell(132,132,0)) && !localImpact.Scene.ContainsVoxel(new Cell(132,132,0)), "surface occupancy removed without mutating original snapshot");
Require(localImpact.Scene.ContainsVoxel(new Cell(132,132,-8)) && localImpact.Scene.ContainsVoxel(new Cell(40,40,0)), "crater retains substrate and distant terrain");
Require(damageFixture.VoxelCount-localImpact.Scene.VoxelCount==localImpact.Metrics.Removed, "exact occupancy delta");
Require(localImpact.Metrics.StoneRemoved>0 && localImpact.Metrics.GroundRemoved>0 &&
    localImpact.Metrics.StoneRemoved+localImpact.Metrics.GroundRemoved==localImpact.Metrics.Removed, "impact removes both elevated stone and ground");
Require(damageFixture.ElevatedVoxelCount-localImpact.Scene.ElevatedVoxelCount==localImpact.Metrics.StoneRemoved, "exact elevated stone delta");
Require(damageFixture.ContainsVoxel(new Cell(141,127,3)) && !localImpact.Scene.ContainsVoxel(new Cell(141,127,3)), "adjacent rock loses actual occupied voxels");
Require(damageFixture.ContainsVoxel(new Cell(147,127,2)) && localImpact.Scene.ContainsVoxel(new Cell(147,127,2)), "far side of impacted rock remains");
Require(damageFixture.ContainsVoxel(new Cell(127,145,3)) && localImpact.Scene.ContainsVoxel(new Cell(127,145,3)), "unaffected distant rock remains");
Require(localImpact.Metrics.StoneRemoved==referenceImpact.Metrics.StoneRemoved && localImpact.Metrics.GroundRemoved==referenceImpact.Metrics.GroundRemoved, "both extraction paths report identical material-group removal");
Require(referenceImpact.Scene.WorldDigest==localImpact.Scene.WorldDigest, "full and localized committed state equivalent");
var referenceGeometry=referenceImpact.Scene.BuildVisual(damageView);
var localGeometry=localImpact.Scene.BuildVisual(damageView);
Require(referenceGeometry.GeometryDigest==localGeometry.GeometryDigest && referenceGeometry.Bytes.SequenceEqual(localGeometry.Bytes), "localized face extraction byte-identical to full rebuild");
Require(localImpact.Metrics.CandidateCells<referenceImpact.Metrics.CandidateCells, "localized face extraction examines fewer candidate cells");
var repeated=localImpact.Scene.ApplyDemoImpact(true);
Require(repeated.Metrics.Removed==0 && repeated.Scene.WorldDigest==localImpact.Scene.WorldDigest, "repeated fixed impact is idempotent");
Require(!localImpact.Scene.ContainsVoxel(new Cell(127,132,0)) && !localImpact.Scene.ContainsVoxel(new Cell(128,132,0)), "impact crosses nominal 16-cell region boundary");
Console.WriteLine("IMPACT " + JsonSerializer.Serialize(new { referenceImpact.Metrics, Local=localImpact.Metrics, localGeometry.FaceCount, localGeometry.VoxelCount, localGeometry.GeometryDigest }));
var beforeDamageGeometry=damageFixture.BuildVisual(damageView);
var patch=GeometryPatch.Create(beforeDamageGeometry.Bytes,localGeometry.Bytes);
Require(patch.Reconstruct(beforeDamageGeometry.Bytes).SequenceEqual(localGeometry.Bytes), "visual patch reconstructs reference bytes exactly");
Require(patch.Changed.Length<localGeometry.Bytes.Length && patch.PrefixBytes>0, "localized mutation transfers fewer packed bytes");
Require(patch.PrefixBytes+patch.Changed.Length+patch.SuffixBytes==patch.NewLength, "patch covers entire new batch");
var noChangePatch=GeometryPatch.Create(localGeometry.Bytes,localGeometry.Bytes);
Require(noChangePatch.Changed.Length==0 && noChangePatch.Reconstruct(localGeometry.Bytes).SequenceEqual(localGeometry.Bytes), "unchanged patch needs no payload");
var sampleRecord=new byte[GeometryPatch.RecordBytes];
var secondRecord=Enumerable.Repeat((byte)1,GeometryPatch.RecordBytes).ToArray();
var thirdRecord=Enumerable.Repeat((byte)2,GeometryPatch.RecordBytes).ToArray();
var syntheticBefore=sampleRecord.Concat(secondRecord).Concat(thirdRecord).ToArray();
var syntheticAfter=sampleRecord.Concat(thirdRecord).ToArray();
var shiftedPatch=GeometryPatch.Create(syntheticBefore,syntheticAfter);
Require(shiftedPatch.PrefixBytes==GeometryPatch.RecordBytes && shiftedPatch.SuffixBytes==GeometryPatch.RecordBytes &&
    shiftedPatch.Changed.Length==0 && shiftedPatch.Reconstruct(syntheticBefore).SequenceEqual(syntheticAfter), "shifted suffix survives removal with empty patch payload");
var reservedCapacity=GeometryPatch.ReserveCapacity(patch.OldLength);
Require(patch.NewLength>patch.OldLength && patch.NewLength<=reservedCapacity, "destruction grows geometry but fits reserved buffer");
Require(reservedCapacity-patch.OldLength>0 && reservedCapacity-patch.OldLength<=1024*1024, "buffer headroom stays bounded");
Require(GeometryPatch.ReserveCapacity(0)==1024*1024, "empty visual batch has bounded growth capacity");
Console.WriteLine("PATCH " + JsonSerializer.Serialize(new { patch.OldLength,patch.NewLength,patch.PrefixBytes,patch.SuffixBytes,Changed=patch.Changed.Length,ReservedCapacity=reservedCapacity }));
var culled=localImpact.Scene.BuildCulledVisual(damageView,390,740);
Require(culled.Geometry.WorldDigest==localGeometry.WorldDigest && culled.Geometry.VoxelCount==localGeometry.VoxelCount, "culling preserves authoritative snapshot");
Require(culled.Geometry.FaceCount<localGeometry.FaceCount && culled.Metrics.VisibleRegions<culled.Metrics.TotalRegions, "offscreen terrain regions omitted");
Require(culled.Geometry.Bytes.Length==(culled.Geometry.FaceCount+localImpact.Scene.SpriteCount)*GeometryPatch.RecordBytes, "culled batch retains all sprites");
var closeCamera=localImpact.Scene.ImpactCamera(390,740);
var closeCulled=localImpact.Scene.BuildCulledVisual(closeCamera,390,740);
Require(closeCulled.Geometry.FaceCount<culled.Geometry.FaceCount, "close-up culls additional terrain");
Require(closeCulled.Geometry.GeometryDigest==localImpact.Scene.BuildCulledVisual(closeCamera,390,740).Geometry.GeometryDigest, "culling deterministic");
var farCulled=localImpact.Scene.BuildCulledVisual(closeCamera.Pan(100000,100000),390,740);
Require(farCulled.Geometry.FaceCount==0 && farCulled.Geometry.WorldDigest==localGeometry.WorldDigest, "fully offscreen terrain omitted without world changes");
var fullView=localImpact.Scene.Fit(390,740,false);
Require(localImpact.Scene.BuildCulledVisual(fullView,390,740).Geometry.Bytes.SequenceEqual(localImpact.Scene.BuildVisual(fullView).Bytes), "all-visible culling retains exact original bytes");
Console.WriteLine("CULLING " + JsonSerializer.Serialize(new { Overview=culled.Metrics,CloseUp=closeCulled.Metrics }));
var cachedFixture=VoxelScene.DamageFixture();
var firstSelection=cachedFixture.BuildCulledVisual(damageView,390,740);
var warmSelection=cachedFixture.BuildCulledVisual(damageView,390,740);
Require(!firstSelection.Metrics.CacheHit && warmSelection.Metrics.CacheHit &&
    firstSelection.Geometry.GeometryDigest==warmSelection.Geometry.GeometryDigest, "camera culling reuses cached region bounds");
var cachedImpact=cachedFixture.ApplyDemoImpact(true);
var cachedAfter=cachedImpact.Scene.BuildCulledVisual(damageView,390,740);
Require(cachedAfter.Metrics.CacheHit && cachedAfter.Metrics.ReusedRegions>0 &&
    cachedAfter.Metrics.RebuiltRegions>0 && cachedAfter.Metrics.RebuiltRegions<cachedAfter.Metrics.ReusedRegions, "impact reuses unaffected region meshes");
Require(cachedAfter.Metrics.ReusedRegions+cachedAfter.Metrics.RebuiltRegions==cachedAfter.Metrics.TotalRegions, "region cache accounts for every retained region");
Require(cachedAfter.Geometry.Bytes.SequenceEqual(culled.Geometry.Bytes), "inherited cache matches fresh reference selection");
Require(cachedFixture.BuildCulledVisual(damageView,390,740).Geometry.Bytes.SequenceEqual(firstSelection.Geometry.Bytes), "new snapshot does not mutate prior region cache");
var overlapReference=referenceImpact.Scene.ApplyImpactAt(143,136,false);
var overlapLocal=cachedImpact.Scene.ApplyImpactAt(143,136,true);
Require(overlapLocal.Metrics.Removed>0 && overlapLocal.Metrics.Removed==overlapReference.Metrics.Removed, "overlapping impact removes additional voxels consistently");
Require(overlapLocal.Scene.WorldDigest==overlapReference.Scene.WorldDigest &&
    overlapLocal.Scene.BuildVisual(damageView).Bytes.SequenceEqual(overlapReference.Scene.BuildVisual(damageView).Bytes), "overlapping impact matches full state and geometry reference");
var overlapCulled=overlapLocal.Scene.BuildCulledVisual(damageView,390,740);
Require(overlapCulled.Geometry.Bytes.SequenceEqual(overlapReference.Scene.BuildCulledVisual(damageView,390,740).Geometry.Bytes) &&
    overlapCulled.Metrics.ReusedRegions>0, "overlapping impact cache matches independently rebuilt regions");
Require(overlapLocal.Scene.ApplyImpactAt(143,136,true).Metrics.Removed==0, "repeat overlapping impact is idempotent");
Console.WriteLine("REGION CACHE " + JsonSerializer.Serialize(new { Cold=firstSelection.Metrics,Warm=warmSelection.Metrics,After=cachedAfter.Metrics,Overlap=overlapCulled.Metrics }));
Require(VoxelScene.Canonical().BuildVisual(view).Bytes.SequenceEqual(VoxelScene.Canonical().BuildVisual(view,true).Bytes), "direct pack matches canonical reference");
Require(clearing.BuildVisual(view).Bytes.SequenceEqual(clearing.BuildVisual(view,true).Bytes), "direct pack matches forest reference including sprites");
Require(localGeometry.Bytes.SequenceEqual(localImpact.Scene.BuildVisual(damageView,true).Bytes), "direct pack matches damaged world reference");
Require(closeCulled.Geometry.Bytes.SequenceEqual(localImpact.Scene.BuildCulledVisual(closeCamera,390,740,referencePacking:true).Geometry.Bytes), "direct pack matches culled reference");
Require(overlapCulled.Geometry.Bytes.SequenceEqual(overlapLocal.Scene.BuildCulledVisual(damageView,390,740,referencePacking:true).Geometry.Bytes), "direct pack matches overlapping impact reference");
Require(farCulled.Geometry.Bytes.SequenceEqual(localImpact.Scene.BuildCulledVisual(closeCamera.Pan(100000,100000),390,740,referencePacking:true).Geometry.Bytes), "direct pack matches sprite-only reference");
var packingSamples=new List<object>();
for(var trial=0;trial<5;trial++)
{
    foreach(var referencePacking in trial%2==0 ? new[]{true,false} : new[]{false,true})
    {
        var allocated=GC.GetAllocatedBytesForCurrentThread();
        var packed=localImpact.Scene.BuildVisual(damageView,referencePacking);
        packingSamples.Add(new { Trial=trial,Reference=referencePacking,packed.PreparationMs,
            AllocatedBytes=GC.GetAllocatedBytesForCurrentThread()-allocated });
        Require(packed.GeometryDigest==localGeometry.GeometryDigest, "repeated pack benchmark preserves geometry");
    }
}
Console.WriteLine("PACKING " + JsonSerializer.Serialize(packingSamples));
Console.WriteLine("PASS ALL");
