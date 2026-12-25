---
name: visual-asset-consistency-qa
description: "Verify generated character images, scene templates, product photos, and AI product demonstration videos against the approved reference and the real listing before presenting, assembling, scheduling, or publishing them."
---

# Visual Asset Consistency QA

## Lock the reference before generating

- Write a trait and scene sheet from the approved reference before any generation, covering face, hair shape and silhouette, skin tone, clothing, props and their orientation, palette, rendering style such as pixel size, camera angle, framing, and the layout and orientation of furniture, background people, and other scene elements.

- List forbidden variants beside the wanted traits, using the exact defects already seen or easily confused, so the generation prompt and the inspection use the same words.

- Generate one pilot scene or one pilot post first and show it for approval when the model, template, or character is new, instead of producing the whole batch on an unproven look.

- Estimate the credit or quota cost of the batch and of likely regenerations before spending it, and stop at the approved amount.

## Inspect every asset, not the filename

- Open every image with the image viewer / screenshot tool and look at it before using it, because a saved file, a plausible filename, and correct dimensions prove nothing about the contents.

- Extract frames from the start, middle, and end of every generated scene and inspect them beside the approved reference, since a character can drift inside one clip even when the first frame matches.

- Build one contact sheet for the batch and compare all items side by side, which exposes one scene rendered smoother, more realistic, or in a different style than the rest.

- Hash the product photos in a batch with a shell hash command and flag identical hashes or identical file sizes across different products, which usually means the same error placeholder was saved under several names.

- Reject grey error placeholders, broken image icons, watermarks, and gibberish text in the scene, even when the file came from an earlier approved batch.

## Check recurring character scenes

- Check face, hair silhouette, and forbidden variants in every extracted frame, and reject the whole scene when any frame fails instead of assembling it and hoping the defect passes unnoticed.

- Check prop orientation against the trait and scene sheet in every frame, such as which side of a phone faces the camera, because generators flip props between scenes.

- Check that style and pixel size match across scenes, and reject a scene that comes back smooth or realistic while the others are pixel art.

- Regenerate a rejected scene with the wanted traits and the forbidden variants stated explicitly, then inspect the replacement from scratch, because a fix for hair can return with a different face.

- Prefer compositing the approved avatar or reusing approved frames over regenerating the face in every scene when two regeneration rounds still drift.

## Check scene geometry and framing

- Check the whole scene for spatial logic, not only the main character, because generators place furniture and background people at angles that contradict the stated camera and setting.

- Verify every repeated element one by one, such as each seat, chair, window, or background person, and reject the image when even one faces a different direction from the rest or from the scene sheet.

- Check for stray, duplicated, floating, or merged objects, including an extra seat beside the character or furniture that belongs to no row, since a correct main subject can hide a broken setting.

- Check framing and body completeness against the scene sheet, including legs, feet, hands, and headroom, and reject crops that cut a body part the template needs whole.

- Treat each user correction as a permanent regression item on the scene sheet, and recheck the full accumulated list after every regeneration, because fixing one defect regularly introduces another, such as a stray object or a new crop.

- Present a regenerated image as a candidate for approval, and call it checked, final, or the official template only after the user approves it or every item on the accumulated list was verified in the opened image, naming any item that could not be verified.

## Check product photos for posts and reels

- Require a real photo of the exact product in every post and reel, and hold the item out of the batch when no real photo exists instead of shipping a placeholder or an icon.

- Match the photo to the listing on model, color, voltage, and included accessories, and flag any substitute photo of a similar product for the user to approve, since a real photo of the wrong variant still misleads buyers.

- Inspect the final rendered post image and a frame from the final reel, not only the source photo, so cropping, template text, price, and discount are legible and the photo is actually visible.

- Keep the post and its reel in the same approved template, typeface, and layout, and recheck both when the template changes.

## Gate AI product demonstration videos on the real listing

- Send the user the exact product link for vetting before spending paid credits or quota on generation when they have asked to approve products first, and generate nothing for that product until they approve it.

- Never generate a demonstration from the product name or title alone, because a plausible name hides the real form factor, size, mounting, and included items and the generator will invent a different product.

- Open the listing and inspect every real product photo before writing the prompt, and note the shape, dimensions, material, mounting or placement, quantity included, and the one correct use action the video must show.

- Pass a real listing photo as the generation reference and name the invented variants to forbid, such as extra holders, bottles, accessories, labels, or a different mounting point, so the prompt carries what the product is not as well as what it is.

- State the credit cost per clip, which pool it draws from such as a daily or monthly allowance, and the total for the planned clips before generating, and keep exploratory format tests inside a small approved budget instead of burning the daily pool on prototypes.

- Reuse an approved opening, mascot cutout, voice, and caption template across products instead of regenerating them per video, and prefer compositing the approved mascot over regenerating the character in each scene.

- Call a pan, zoom, or shake over a still image a motion photo, never an animated demonstration, and say plainly when true animation is unavailable instead of presenting the still as video.

- Assume text rendered inside a generated clip will come back garbled, plan to add banners and words in the edit, and inspect the edited finish for flat panels, halos, and mismatched shine before calling it final or official.

- Compare frames from the finished demonstration against the listing photos one by one for product shape, count, mounting, and correct use, and reject the clip when the action shows a use the real product cannot perform, however polished it looks.

- Deliver each finished video for the user's approval before publishing, with the credits spent and the remaining balance, and name any defect that survived instead of burying it in the delivery note.

## Assemble, schedule, and report

- Assemble or schedule only items on the pass list, and keep rejected files out of the output folder or clearly renamed so a later batch cannot pick them up by name.

- Check the connector permission mode before a scheduling batch and group the approval into one decision, so the user is not called item by item and the batch does not stop half swapped.

- Read back each scheduled item and check its thumbnail, caption, price, and time, because scheduling accepted is not proof the right media went in.

- Report per item what passed, what was rejected and why, and what was replaced, and name anything still unverified instead of calling the batch ready.

## Alternatives for better results

- Render at low resolution and upscale with nearest neighbor when uniform pixelation matters, instead of asking a generator for pixel art scene by scene.

- Keep a verified photo library where each file was opened and matched to its listing once, since folders accumulate placeholders over time.

- Show the contact sheet to the user before assembly when the batch is large or credits are scarce, so one approval covers the look of the whole set.
