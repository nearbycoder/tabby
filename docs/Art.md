# Making Night Shift

The game's two title illustrations came from the built-in ImageGen tool. They live in [Skyline.png](../Game/Assets/Graphics/Skyline.png) and [Title.png](../Game/Assets/Graphics/Title.png). The landing page uses WebP encodings of those files. No footage or assets from other games went into the art.

## Key illustration

Use case: illustration-story. Asset type: ultra wide landscape key art background for an original premium 2D pixel arcade game. Make a stunning full-bleed 16:9, wide landscape piece of hand-pixelled 1990s Japanese game box art with very deliberate visible square pixel clusters, clean dark outlines, stepped highlights, detailed but crisp, expressive and cinematic. NO lettering anywhere, no logo, no words, no UI. The hero is Gizmo, a fluffy plump adorable yet fearless orange tabby kitten, three dark copper forehead stripes and striped cheeks, a creamy muzzle and chest, white front paws, large sparkling dark determined eyes with confident angled brows, a tiny pink nose and little fang, flying long fluttering scarlet scarf with a round gold bell at the neck. In a very dynamic foreshortened pose leaping in midair toward the left viewer, one large extended paw, running rear feet and curved striped tail, face in a three-quarter view looking a little left and down. The kitten is LARGE, takes up 60% of the image height, centered at x=72%, y=48%, all of the face to the RIGHT of the centerline. Put a large pale buttery pixel full moon in the blue sky behind its head and a spray of warm golden glints, speed lines and tiny pixel stars. A few much smaller mischievous snack ghosts chase on the far right: a floating white triangular rice ball with a dark seaweed patch, little pink ghostly flames; a round plum purple fanged bat. Below, layered Japanese tiled rooftops with warm red paper lanterns and power wires, rising electric blue, lavender, magenta and teal windows of a sprawling dense enchanted night city, puffy blue clouds. Incredible depth of detail at bottom and edges. The LEFT 43% of the image MUST be mostly empty, calm dark midnight blue sky with only sparse tiny stars and subtle cloud wisps so a title can be overlaid there later. Skyline low on the left in bottom 22%. Vibrant saturated game colors, inky navy shadows, luscious turquoise rim light, bold warm orange/cool blues contrast. Beautiful authentic pixel art clusters throughout at about 480x270 logical resolution enlarged, consistent crisp chunky hard pixels, no blurring, no 3D, no vector, no gritty grain, no distressed effects, no borders, no typography.

## Wordmark

Use case: logo-brand. Create ONLY the standalone transparent pixel-art title lettering for an original arcade game, a deliberately designed, extremely legible video game wordmark. Wide aspect ratio, about 2:1, fill the canvas nearly edge-to-edge with minimal transparent margin. Exact spelling, two lines of text: "GIZMO'S" on line 1, "NIGHT SHIFT" on line 2. First line HUGE playful thick forward-slanted chunky custom retro arcade tile letters, subtle arc, slightly irregular baseline, cream-white tops with stepped golden-yellow and tangerine bottom shading, yellow-white glints, thick dark navy outlines, brick red-orange extrusion with chunky dark ink shadow. The apostrophe must be present. Two little orange striped tabby cat ears peeking above the G and S, playful micro details, just a few 4-point diamond pixel sparkles. Second line a bit smaller tightly nestled underneath in one line, wide forward-leaning pixel block capitals, ice white to bright cyan and deeper sky blue stepped shading with indigo extrusion, thick dark midnight blue outlines. Use high contrast, chunky crisp square pixels at a consistent grid like 16-bit pixel art, highly polished title screen arcade logo. Whole emblem has a dark ink silhouette so that it reads over a cobalt blue sky. No solid background, completely transparent alpha around the edges. NO words except GIZMO'S NIGHT SHIFT. No cats, no faces, no characters, no scenery or framing box, no objects other than title and tiny ornaments. Avoid soft glow, fine print, extra text, gradients or blurry strokes.

## In-game art

The character frames, props, icons, effects and bitmap alphabet are drawn on integer grids in [Tools/art](../Tools/art). Run `node Tools/art/build.mjs` with Node 22 or newer to pack the atlas and export the website sprites.

## Higher resolution pass on the key illustration

Use case: stylized-concept. Refine the supplied original game illustration for a slightly higher resolution pixel art style. Keep the same original orange tabby kitten Gizmo, pose, joyful determined face, red scarf with gold bell, purple bat and onigiri, rooftop Japanese night city, same rich colors and overall wide layout. Repaint with much finer hand-placed pixel clusters in the style of detailed 32-bit era HD pixel art at about 900x500 logical resolution. More subtle detail in the irises, stripe edges, fur tufts, scarf folds, rim highlights, clouds, stars and city. Preserve clearly visible small crisp square pixel steps, no smoothing, no blur, no brush strokes, no 3D. Fill the wide landscape 16:9 canvas edge to edge. Keep the hero's head centered at 65% across and its reaching paw starting at 41% across, leaving the LEFT 40% of the sky very calm dark deep midnight indigo blue with only little stars, for title lettering that will be added separately. Lush harmonious moonlight and warm lanterns, starry sky, warm orange foreground against the cool blue. Do not add ANY text, logos, UI, borders or letters.

## The illustrated collection

The [illustration sheets](../Art/Illustrated) include the original transparent PNGs and the corresponding generation prompts. The creature and toy sheets were developed from the small original sprite designs. The matching sketches can be reproduced with `node Tools/art/sketches.mjs`. The built-in image generator produced the detailed illustrations. You can rebuild the game and both atlases from checked-in files without an image generation service.

| Source sheets | Contents | Atlas entries |
| --- | --- | --- |
| mob0 through mob9 | 110 ordinary spirits and 10 bosses | 0–119 |
| toy0 through toy4 | 50 toy icons in five sheets | 120–169 |
| cats | Four free tabbies and eight named looks | 170–181 |
| perks | Twelve individual perk icons | 182–193 |

[ArtPipeline](../Game/Assets/Editor/ArtPipeline.cs) looks for the transparent gutters, trims each silhouette, and samples the colors with alpha weighting. The final 2048 × 2048 texture has a 146-pixel cell pitch and up to 136 visible pixels per icon. The site uses those same cell coordinates. Two spare cells remain at the end.

Five paired [skyline paintings](../Art/Skylines) supply the ten distant city views. The art pipeline gives each district a 1024 × 408 region of a shared texture. In play those views move more slowly than the foreground. The integer sprite generator adds the roof tiles, lanterns, trees, pickup symbols and spark effects.

The alternate Pocket setting uses four small frames per spirit and smaller toy art. Gizmo’s twelve looks each have twelve 88 × 88 movement and action frames. The ten [boss motifs](../Tools/art/omens.mjs) run from a spiral fish cake to a nova. During the wind-up, the motif appears around the boss before it leaves the sprite. Pocket mode uses plain high-contrast dots for those shots.

See [Build.md](Build.md) for the rebuild order.
