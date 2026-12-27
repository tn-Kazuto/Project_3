package com.jamesthew.culinary.presentation.studio

import android.content.Context
import android.net.Uri
import android.provider.OpenableColumns
import androidx.activity.compose.rememberLauncherForActivityResult
import androidx.activity.result.contract.ActivityResultContracts
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.background
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.lazy.LazyRow
import androidx.compose.foundation.lazy.items
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.CloudUpload
import androidx.compose.material.icons.filled.Delete
import androidx.compose.material.icons.filled.Info
import androidx.compose.material.icons.filled.PlayCircleOutline
import androidx.compose.material.icons.filled.VideoFile
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.draw.clip
import androidx.compose.ui.layout.ContentScale
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import coil.compose.AsyncImage
import com.jamesthew.culinary.core.i18n.LocalAppStrings
import com.jamesthew.culinary.core.network.resolveMediaUrl
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.CategoryDto
import com.jamesthew.culinary.data.remote.model.RecipeDto
import com.jamesthew.culinary.data.remote.model.TipDto
import com.jamesthew.culinary.presentation.home.ContestModalShell
import com.jamesthew.culinary.presentation.recipe.video.RecipeVideoPlayer
import com.jamesthew.culinary.presentation.recipe.video.parseRecipeVideo

private const val MAX_IMAGE_BYTES = 10L * 1024L * 1024L
private const val MAX_VIDEO_BYTES = 50L * 1024L * 1024L

data class RecipeFormPayload(
    val categoryId: Int,
    val title: String,
    val ingredients: String,
    val cookingProcedure: String,
    val imageUrl: String?,
    val thumbnailUrl: String?,
    val videoUrl: String?,
    val contentType: String,
    val isFree: Boolean
)

data class TipFormPayload(
    val title: String,
    val content: String,
    val videoUrl: String?,
    val isFree: Boolean
)

@Composable
internal fun RecipeEditorModal(
    editingRecipe: RecipeDto?,
    categories: List<CategoryDto>,
    isAdmin: Boolean,
    isSubmitting: Boolean,
    isUploadingImage: Boolean,
    uploadError: String?,
    isUploadingVideo: Boolean,
    videoUploadError: String?,
    serverError: String?,
    onUploadImage: (bytes: ByteArray, fileName: String, mimeType: String, onUploaded: (String) -> Unit) -> Unit,
    onClearUploadError: () -> Unit,
    onUploadVideo: (bytes: ByteArray, fileName: String, mimeType: String, onUploaded: (String) -> Unit) -> Unit,
    onClearVideoUploadError: () -> Unit,
    onDismiss: () -> Unit,
    onSubmit: (RecipeFormPayload) -> Unit
) {
    val s = LocalAppStrings.current
    val isEdit = editingRecipe != null

    var title by remember(editingRecipe) { mutableStateOf(editingRecipe?.title.orEmpty()) }
    var selectedCategoryId by remember(editingRecipe, categories) {
        mutableStateOf(
            editingRecipe?.categoryId?.takeIf { it > 0 }
                ?: categories.firstOrNull()?.categoryId
                ?: 1
        )
    }
    var contentType by remember(editingRecipe) {
        mutableStateOf(editingRecipe?.contentType?.uppercase()?.ifBlank { "ARTICLE" } ?: "ARTICLE")
    }
    var ingredients by remember(editingRecipe) { mutableStateOf(editingRecipe?.ingredients.orEmpty()) }
    var procedure by remember(editingRecipe) { mutableStateOf(editingRecipe?.cookingProcedure.orEmpty()) }
    var imageUrl by remember(editingRecipe) { mutableStateOf(editingRecipe?.imageUrl.orEmpty()) }
    var thumbnailUrl by remember(editingRecipe) { mutableStateOf(editingRecipe?.thumbnailUrl.orEmpty()) }
    var videoUrl by remember(editingRecipe) { mutableStateOf(editingRecipe?.videoUrl.orEmpty()) }
    var isFree by remember(editingRecipe) { mutableStateOf(editingRecipe?.isFree ?: false) }
    var localError by remember { mutableStateOf<String?>(null) }

    val mediaFormats = remember(s) {
        listOf(
            "ARTICLE" to s.formatArticle,
            "VIDEO" to s.formatVideo,
            "TALKSHOW" to s.formatTalkshow,
            "LIVESHOW" to s.formatLiveshow
        )
    }

    val busy = isSubmitting || isUploadingImage || isUploadingVideo
    val canSubmit = !busy &&
        title.isNotBlank() &&
        ingredients.isNotBlank() &&
        procedure.isNotBlank()

    ContestModalShell(
        eyebrow = s.studioEyebrow,
        title = if (isEdit) s.editRecipeTitle else s.addNewRecipe.removePrefix("+ ").trim(),
        onDismiss = { if (!busy) onDismiss() },
        footer = {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                OutlinedButton(
                    onClick = onDismiss,
                    enabled = !busy,
                    modifier = Modifier.weight(1f).height(46.dp),
                    shape = RoundedCornerShape(8.dp),
                    border = BorderStroke(1.dp, LuxuryBorderLight)
                ) {
                    Text(s.cancel, color = LuxuryInkPrimary, fontWeight = FontWeight.SemiBold)
                }
                Button(
                    enabled = canSubmit,
                    onClick = {
                        if (isUploadingImage || isUploadingVideo) {
                            localError = s.uploadingWaitError
                            return@Button
                        }
                        val trimmedVideo = videoUrl.trim()
                        if (trimmedVideo.isNotEmpty() && parseRecipeVideo(trimmedVideo) == null) {
                            localError = s.invalidVideoUrlError
                            return@Button
                        }
                        localError = null
                        val trimmedImage = imageUrl.trim().ifBlank { null }
                        val trimmedThumb = thumbnailUrl.trim().ifBlank { null } ?: trimmedImage
                        val resolvedVideo = trimmedVideo.ifBlank { null }
                        val resolvedFormat = if (resolvedVideo != null && contentType == "ARTICLE") {
                            "VIDEO"
                        } else {
                            contentType
                        }
                        onSubmit(
                            RecipeFormPayload(
                                categoryId = selectedCategoryId,
                                title = title.trim(),
                                ingredients = ingredients.trim(),
                                cookingProcedure = procedure.trim(),
                                imageUrl = trimmedImage,
                                thumbnailUrl = trimmedThumb,
                                videoUrl = resolvedVideo,
                                contentType = resolvedFormat,
                                isFree = isAdmin && isFree
                            )
                        )
                    },
                    modifier = Modifier.weight(1.45f).height(46.dp),
                    shape = RoundedCornerShape(8.dp),
                    colors = ButtonDefaults.buttonColors(
                        containerColor = LuxuryCharcoal,
                        contentColor = LuxuryTextOnDark
                    )
                ) {
                    if (isSubmitting) {
                        CircularProgressIndicator(
                            color = LuxuryGoldLight,
                            strokeWidth = 2.dp,
                            modifier = Modifier.size(16.dp)
                        )
                        Spacer(modifier = Modifier.width(8.dp))
                        Text(s.savingLabel, fontWeight = FontWeight.Bold)
                    } else {
                        Text(
                            text = if (isEdit) s.saveChanges else s.publishItem,
                            fontWeight = FontWeight.Bold
                        )
                    }
                }
            }
        }
    ) {
        val displayError = localError ?: serverError
        if (!displayError.isNullOrBlank()) {
            StudioInlineAlert(text = displayError, isError = true)
        }

        OutlinedTextField(
            value = title,
            onValueChange = { title = it },
            label = { Text(s.recipeTitleLabel) },
            placeholder = { Text("e.g. Classic Beef Bourguignon", fontSize = 12.sp) },
            singleLine = true,
            modifier = Modifier.fillMaxWidth()
        )

        if (categories.isNotEmpty()) {
            Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                Text(
                    text = s.categoryLabel,
                    style = MaterialTheme.typography.labelSmall.copy(
                        color = LuxuryGoldDark,
                        fontWeight = FontWeight.Bold
                    )
                )
                LazyRow(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                    items(categories, key = { it.categoryId }) { cat ->
                        val selected = selectedCategoryId == cat.categoryId
                        FilterChip(
                            selected = selected,
                            onClick = { selectedCategoryId = cat.categoryId },
                            label = {
                                Text(
                                    text = cat.categoryName,
                                    fontSize = 12.sp,
                                    fontWeight = if (selected) FontWeight.Bold else FontWeight.Medium,
                                    color = if (selected) LuxuryTextOnDark else LuxuryInkPrimary
                                )
                            },
                            colors = FilterChipDefaults.filterChipColors(
                                selectedContainerColor = LuxuryCharcoal,
                                containerColor = LuxuryCardWhite
                            )
                        )
                    }
                }
            }
        }

        // Media Format selector (mirrors Web AdminRecipeModal / CatalogDtos ContentType)
        Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
            Text(
                text = s.mediaFormatLabel,
                style = MaterialTheme.typography.labelSmall.copy(
                    color = LuxuryGoldDark,
                    fontWeight = FontWeight.Bold
                )
            )
            LazyRow(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                items(mediaFormats, key = { it.first }) { (key, label) ->
                    val selected = contentType == key
                    FilterChip(
                        selected = selected,
                        onClick = { contentType = key },
                        label = {
                            Text(
                                text = label,
                                fontSize = 12.sp,
                                fontWeight = if (selected) FontWeight.Bold else FontWeight.Medium,
                                color = if (selected) LuxuryTextOnDark else LuxuryInkPrimary
                            )
                        },
                        colors = FilterChipDefaults.filterChipColors(
                            selectedContainerColor = LuxuryCharcoal,
                            containerColor = LuxuryCardWhite
                        )
                    )
                }
            }
        }

        OutlinedTextField(
            value = ingredients,
            onValueChange = { ingredients = it },
            label = { Text(s.ingredientsLabel) },
            placeholder = { Text(s.ingredientsPlaceholder, fontSize = 12.sp) },
            minLines = 3,
            maxLines = 6,
            modifier = Modifier.fillMaxWidth()
        )

        OutlinedTextField(
            value = procedure,
            onValueChange = { procedure = it },
            label = { Text(s.procedureLabel) },
            placeholder = { Text(s.procedurePlaceholder, fontSize = 12.sp) },
            minLines = 4,
            maxLines = 8,
            modifier = Modifier.fillMaxWidth()
        )

        // Video Upload + Link + Live Preview (mirrors Web RecipeVideoField)
        StudioVideoField(
            videoUrl = videoUrl,
            onVideoUrlChange = { newUrl ->
                videoUrl = newUrl
                localError = null
                if (newUrl.isNotBlank() && contentType == "ARTICLE") {
                    contentType = "VIDEO"
                }
            },
            isBusy = busy,
            isUploadingVideo = isUploadingVideo,
            videoUploadError = videoUploadError,
            onUploadVideo = onUploadVideo,
            onClearVideoUploadError = onClearVideoUploadError,
            onLocalError = { localError = it }
        )

        // Dish Image URL + Device Upload + Live Preview (mirrors Web MyRecipesPage)
        StudioImageField(
            imageUrl = imageUrl,
            onImageUrlChange = { imageUrl = it },
            isBusy = busy,
            isUploadingImage = isUploadingImage,
            uploadError = uploadError,
            onUploadImage = onUploadImage,
            onClearUploadError = onClearUploadError,
            onLocalError = { localError = it }
        )

        OutlinedTextField(
            value = thumbnailUrl,
            onValueChange = { thumbnailUrl = it },
            label = { Text(s.thumbnailUrlLabel) },
            placeholder = { Text("https://... or /api/upload/recipes/...", fontSize = 12.sp) },
            singleLine = true,
            modifier = Modifier.fillMaxWidth()
        )

        VisibilityPolicyCard(
            isAdmin = isAdmin,
            isFree = isFree,
            onIsFreeChange = { isFree = it }
        )
    }
}

@Composable
internal fun TipEditorModal(
    editingTip: TipDto?,
    isAdmin: Boolean,
    isSubmitting: Boolean,
    isUploadingImage: Boolean,
    uploadError: String?,
    isUploadingVideo: Boolean,
    videoUploadError: String?,
    serverError: String?,
    onUploadImage: (bytes: ByteArray, fileName: String, mimeType: String, onUploaded: (String) -> Unit) -> Unit,
    onClearUploadError: () -> Unit,
    onUploadVideo: (bytes: ByteArray, fileName: String, mimeType: String, onUploaded: (String) -> Unit) -> Unit,
    onClearVideoUploadError: () -> Unit,
    onDismiss: () -> Unit,
    onSubmit: (TipFormPayload) -> Unit
) {
    val s = LocalAppStrings.current
    val isEdit = editingTip != null

    var title by remember(editingTip) { mutableStateOf(editingTip?.title.orEmpty()) }
    var content by remember(editingTip) { mutableStateOf(editingTip?.content.orEmpty()) }
    var videoUrl by remember(editingTip) { mutableStateOf(editingTip?.videoUrl.orEmpty()) }
    var imageUrl by remember(editingTip) { mutableStateOf("") }
    var isFree by remember(editingTip) { mutableStateOf(editingTip?.isFree ?: false) }
    var localError by remember { mutableStateOf<String?>(null) }

    val busy = isSubmitting || isUploadingImage || isUploadingVideo
    val canSubmit = !busy && title.isNotBlank() && content.isNotBlank()

    ContestModalShell(
        eyebrow = s.studioEyebrow,
        title = if (isEdit) s.editTipTitle else s.addNewTip.removePrefix("+ ").trim(),
        onDismiss = { if (!busy) onDismiss() },
        footer = {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                OutlinedButton(
                    onClick = onDismiss,
                    enabled = !busy,
                    modifier = Modifier.weight(1f).height(46.dp),
                    shape = RoundedCornerShape(8.dp),
                    border = BorderStroke(1.dp, LuxuryBorderLight)
                ) {
                    Text(s.cancel, color = LuxuryInkPrimary, fontWeight = FontWeight.SemiBold)
                }
                Button(
                    enabled = canSubmit,
                    onClick = {
                        if (isUploadingImage || isUploadingVideo) {
                            localError = s.uploadingWaitError
                            return@Button
                        }
                        val trimmedVideo = videoUrl.trim()
                        if (trimmedVideo.isNotEmpty() && parseRecipeVideo(trimmedVideo) == null) {
                            localError = s.invalidVideoUrlError
                            return@Button
                        }
                        localError = null
                        onSubmit(
                            TipFormPayload(
                                title = title.trim(),
                                content = content.trim(),
                                videoUrl = trimmedVideo.ifBlank { null },
                                isFree = isAdmin && isFree
                            )
                        )
                    },
                    modifier = Modifier.weight(1.45f).height(46.dp),
                    shape = RoundedCornerShape(8.dp),
                    colors = ButtonDefaults.buttonColors(
                        containerColor = LuxuryCharcoal,
                        contentColor = LuxuryTextOnDark
                    )
                ) {
                    if (isSubmitting) {
                        CircularProgressIndicator(
                            color = LuxuryGoldLight,
                            strokeWidth = 2.dp,
                            modifier = Modifier.size(16.dp)
                        )
                        Spacer(modifier = Modifier.width(8.dp))
                        Text(s.savingLabel, fontWeight = FontWeight.Bold)
                    } else {
                        Text(
                            text = if (isEdit) s.saveChanges else s.publishItem,
                            fontWeight = FontWeight.Bold
                        )
                    }
                }
            }
        }
    ) {
        val displayError = localError ?: serverError
        if (!displayError.isNullOrBlank()) {
            StudioInlineAlert(text = displayError, isError = true)
        }

        OutlinedTextField(
            value = title,
            onValueChange = { title = it },
            label = { Text(s.tipTitleLabel) },
            placeholder = { Text("e.g. How to Keep Herbs Fresh", fontSize = 12.sp) },
            singleLine = true,
            modifier = Modifier.fillMaxWidth()
        )

        OutlinedTextField(
            value = content,
            onValueChange = { content = it },
            label = { Text(s.tipContentLabel) },
            placeholder = { Text(s.tipContentPlaceholder, fontSize = 12.sp) },
            minLines = 5,
            maxLines = 10,
            modifier = Modifier.fillMaxWidth()
        )

        // Video Upload + Link + Live Preview
        StudioVideoField(
            videoUrl = videoUrl,
            onVideoUrlChange = {
                videoUrl = it
                localError = null
            },
            isBusy = busy,
            isUploadingVideo = isUploadingVideo,
            videoUploadError = videoUploadError,
            onUploadVideo = onUploadVideo,
            onClearVideoUploadError = onClearVideoUploadError,
            onLocalError = { localError = it }
        )

        // Dish Image URL + Device Upload + Live Preview (mirrors Web MyRecipesPage Tip modal)
        StudioImageField(
            imageUrl = imageUrl,
            onImageUrlChange = { imageUrl = it },
            isBusy = busy,
            isUploadingImage = isUploadingImage,
            uploadError = uploadError,
            onUploadImage = onUploadImage,
            onClearUploadError = onClearUploadError,
            onLocalError = { localError = it }
        )

        VisibilityPolicyCard(
            isAdmin = isAdmin,
            isFree = isFree,
            onIsFreeChange = { isFree = it }
        )
    }
}

@Composable
private fun StudioVideoField(
    videoUrl: String,
    onVideoUrlChange: (String) -> Unit,
    isBusy: Boolean,
    isUploadingVideo: Boolean,
    videoUploadError: String?,
    onUploadVideo: (bytes: ByteArray, fileName: String, mimeType: String, onUploaded: (String) -> Unit) -> Unit,
    onClearVideoUploadError: () -> Unit,
    onLocalError: (String) -> Unit
) {
    val s = LocalAppStrings.current
    val context = LocalContext.current
    var showPreview by remember(videoUrl) { mutableStateOf(false) }
    val parsedVideo = remember(videoUrl) { parseRecipeVideo(videoUrl) }

    val videoPicker = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.GetContent()
    ) { uri: Uri? ->
        if (uri == null) return@rememberLauncherForActivityResult
        onClearVideoUploadError()
        val picked = readUriMediaBytes(
            context = context,
            uri = uri,
            maxBytes = MAX_VIDEO_BYTES,
            defaultMime = "video/mp4",
            defaultExt = ".mp4",
            prefix = "video"
        )
        when (picked) {
            is PickedMediaResult.Success -> {
                onUploadVideo(picked.bytes, picked.fileName, picked.mimeType) { uploadedUrl ->
                    onVideoUrlChange(uploadedUrl)
                }
            }
            is PickedMediaResult.Failure -> onLocalError(picked.message)
        }
    }

    Surface(
        color = LuxuryCardWhite,
        shape = RoundedCornerShape(10.dp),
        border = BorderStroke(1.dp, LuxuryBorderLight),
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(
            modifier = Modifier.padding(12.dp),
            verticalArrangement = Arrangement.spacedBy(8.dp)
        ) {
            Text(
                text = s.videoSectionTitle,
                style = MaterialTheme.typography.labelMedium.copy(
                    color = LuxuryGoldDark,
                    fontWeight = FontWeight.Bold
                )
            )

            OutlinedButton(
                onClick = { videoPicker.launch("video/*") },
                enabled = !isBusy,
                shape = RoundedCornerShape(8.dp),
                border = BorderStroke(1.dp, LuxuryGoldDark),
                modifier = Modifier.fillMaxWidth()
            ) {
                if (isUploadingVideo) {
                    CircularProgressIndicator(
                        color = LuxuryGoldDark,
                        strokeWidth = 2.dp,
                        modifier = Modifier.size(16.dp)
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(s.uploadingVideoLabel, color = LuxuryCharcoal, fontWeight = FontWeight.Bold, fontSize = 12.sp)
                } else {
                    Icon(
                        imageVector = Icons.Default.VideoFile,
                        contentDescription = null,
                        tint = LuxuryGoldDark,
                        modifier = Modifier.size(18.dp)
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(s.uploadVideoBtn, color = LuxuryCharcoal, fontWeight = FontWeight.Bold, fontSize = 12.sp)
                }
            }

            OutlinedTextField(
                value = videoUrl,
                onValueChange = onVideoUrlChange,
                label = { Text(s.videoLinkLabel) },
                placeholder = { Text(s.videoUrlPlaceholder, fontSize = 12.sp) },
                singleLine = true,
                enabled = !isUploadingVideo,
                modifier = Modifier.fillMaxWidth()
            )

            Text(
                text = s.videoSupportedHint,
                style = MaterialTheme.typography.labelSmall.copy(color = LuxuryInkSecondary)
            )

            when {
                !videoUploadError.isNullOrBlank() -> {
                    Text(
                        text = videoUploadError,
                        style = MaterialTheme.typography.bodySmall.copy(color = LuxuryError)
                    )
                }
                videoUrl.isNotBlank() && parsedVideo == null && !isUploadingVideo -> {
                    Text(
                        text = s.invalidVideoUrlError,
                        style = MaterialTheme.typography.bodySmall.copy(color = LuxuryError)
                    )
                }
                parsedVideo != null && !isUploadingVideo -> {
                    Row(
                        modifier = Modifier.fillMaxWidth(),
                        horizontalArrangement = Arrangement.SpaceBetween,
                        verticalAlignment = Alignment.CenterVertically
                    ) {
                        Text(
                            text = s.videoReadyLabel,
                            style = MaterialTheme.typography.bodySmall.copy(
                                color = LuxurySuccess,
                                fontWeight = FontWeight.SemiBold
                            )
                        )
                        TextButton(
                            onClick = { showPreview = !showPreview },
                            contentPadding = PaddingValues(horizontal = 8.dp, vertical = 2.dp)
                        ) {
                            Icon(
                                imageVector = Icons.Default.PlayCircleOutline,
                                contentDescription = null,
                                tint = LuxuryGoldDark,
                                modifier = Modifier.size(16.dp)
                            )
                            Spacer(modifier = Modifier.width(4.dp))
                            Text(
                                text = if (showPreview) s.hideVideoPreview else s.videoPreviewToggle,
                                color = LuxuryCharcoal,
                                fontWeight = FontWeight.Bold,
                                fontSize = 12.sp
                            )
                        }
                    }

                    if (showPreview) {
                        RecipeVideoPlayer(
                            source = parsedVideo,
                            modifier = Modifier
                                .fillMaxWidth()
                                .aspectRatio(16f / 9f)
                                .clip(RoundedCornerShape(8.dp))
                        )
                    }
                }
            }
        }
    }
}

@Composable
private fun StudioImageField(
    imageUrl: String,
    onImageUrlChange: (String) -> Unit,
    isBusy: Boolean,
    isUploadingImage: Boolean,
    uploadError: String?,
    onUploadImage: (bytes: ByteArray, fileName: String, mimeType: String, onUploaded: (String) -> Unit) -> Unit,
    onClearUploadError: () -> Unit,
    onLocalError: (String) -> Unit
) {
    val s = LocalAppStrings.current
    val context = LocalContext.current

    val imagePicker = rememberLauncherForActivityResult(
        contract = ActivityResultContracts.GetContent()
    ) { uri: Uri? ->
        if (uri == null) return@rememberLauncherForActivityResult
        onClearUploadError()
        val picked = readUriMediaBytes(
            context = context,
            uri = uri,
            maxBytes = MAX_IMAGE_BYTES,
            defaultMime = "image/jpeg",
            defaultExt = ".jpg",
            prefix = "dish"
        )
        when (picked) {
            is PickedMediaResult.Success -> {
                onUploadImage(picked.bytes, picked.fileName, picked.mimeType) { uploadedUrl ->
                    onImageUrlChange(uploadedUrl)
                }
            }
            is PickedMediaResult.Failure -> onLocalError(picked.message)
        }
    }

    Surface(
        color = LuxuryCardWhite,
        shape = RoundedCornerShape(10.dp),
        border = BorderStroke(1.dp, LuxuryBorderLight),
        modifier = Modifier.fillMaxWidth()
    ) {
        Column(
            modifier = Modifier.padding(12.dp),
            verticalArrangement = Arrangement.spacedBy(8.dp)
        ) {
            Text(
                text = s.imageSectionTitle,
                style = MaterialTheme.typography.labelMedium.copy(
                    color = LuxuryGoldDark,
                    fontWeight = FontWeight.Bold
                )
            )

            OutlinedTextField(
                value = imageUrl,
                onValueChange = onImageUrlChange,
                label = { Text(s.imageUrlLabel) },
                placeholder = { Text("https://... or /api/upload/recipes/...", fontSize = 12.sp) },
                singleLine = true,
                enabled = !isUploadingImage,
                modifier = Modifier.fillMaxWidth()
            )

            OutlinedButton(
                onClick = { imagePicker.launch("image/*") },
                enabled = !isBusy,
                shape = RoundedCornerShape(8.dp),
                border = BorderStroke(1.dp, LuxuryGoldDark),
                modifier = Modifier.fillMaxWidth()
            ) {
                if (isUploadingImage) {
                    CircularProgressIndicator(
                        color = LuxuryGoldDark,
                        strokeWidth = 2.dp,
                        modifier = Modifier.size(16.dp)
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(s.uploadingPhotoLabel, color = LuxuryCharcoal, fontWeight = FontWeight.Bold, fontSize = 12.sp)
                } else {
                    Icon(
                        imageVector = Icons.Default.CloudUpload,
                        contentDescription = null,
                        tint = LuxuryGoldDark,
                        modifier = Modifier.size(18.dp)
                    )
                    Spacer(modifier = Modifier.width(8.dp))
                    Text(s.uploadPhotoBtn, color = LuxuryCharcoal, fontWeight = FontWeight.Bold, fontSize = 12.sp)
                }
            }

            Text(
                text = s.uploadImageHint,
                style = MaterialTheme.typography.labelSmall.copy(color = LuxuryInkSecondary)
            )

            if (!uploadError.isNullOrBlank()) {
                Text(
                    text = uploadError,
                    style = MaterialTheme.typography.bodySmall.copy(color = LuxuryError)
                )
            }

            val previewUrl = resolveMediaUrl(imageUrl)
            if (previewUrl != null) {
                Row(
                    modifier = Modifier
                        .fillMaxWidth()
                        .clip(RoundedCornerShape(8.dp))
                        .background(LuxuryCanvasSecondary)
                        .padding(8.dp),
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(12.dp)
                ) {
                    AsyncImage(
                        model = previewUrl,
                        contentDescription = s.imagePreviewLabel,
                        modifier = Modifier
                            .size(width = 84.dp, height = 60.dp)
                            .clip(RoundedCornerShape(6.dp)),
                        contentScale = ContentScale.Crop
                    )
                    Text(
                        text = s.imagePreviewLabel,
                        style = MaterialTheme.typography.labelSmall.copy(color = LuxuryInkSecondary)
                    )
                }
            }
        }
    }
}

@Composable
private fun VisibilityPolicyCard(
    isAdmin: Boolean,
    isFree: Boolean,
    onIsFreeChange: (Boolean) -> Unit
) {
    val s = LocalAppStrings.current
    if (isAdmin) {
        Surface(
            color = LuxuryCanvasSecondary,
            shape = RoundedCornerShape(10.dp),
            border = BorderStroke(1.dp, LuxuryBorderLight),
            modifier = Modifier.fillMaxWidth()
        ) {
            Row(
                modifier = Modifier
                    .fillMaxWidth()
                    .padding(horizontal = 14.dp, vertical = 12.dp),
                verticalAlignment = Alignment.CenterVertically,
                horizontalArrangement = Arrangement.SpaceBetween
            ) {
                Column(modifier = Modifier.weight(1f).padding(end = 12.dp)) {
                    Text(
                        text = s.freePublicAccessTitle,
                        style = MaterialTheme.typography.titleSmall.copy(
                            color = LuxuryInkPrimary,
                            fontWeight = FontWeight.Bold
                        )
                    )
                    Text(
                        text = s.freePublicAccessSubtitle,
                        style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkSecondary)
                    )
                }
                Switch(checked = isFree, onCheckedChange = onIsFreeChange)
            }
        }
    } else {
        Surface(
            color = LuxuryGoldSoftBg,
            shape = RoundedCornerShape(8.dp),
            border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.6f)),
            modifier = Modifier.fillMaxWidth()
        ) {
            Row(
                modifier = Modifier.padding(12.dp),
                verticalAlignment = Alignment.Top,
                horizontalArrangement = Arrangement.spacedBy(8.dp)
            ) {
                Icon(
                    imageVector = Icons.Default.Info,
                    contentDescription = null,
                    tint = LuxuryGoldDark,
                    modifier = Modifier.size(18.dp)
                )
                Text(
                    text = s.memberVisibilityNote,
                    style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkPrimary)
                )
            }
        }
    }
}

@Composable
internal fun ConfirmDeleteDialog(
    title: String,
    message: String,
    itemTitle: String,
    onDismiss: () -> Unit,
    onConfirm: () -> Unit
) {
    val s = LocalAppStrings.current
    AlertDialog(
        onDismissRequest = onDismiss,
        containerColor = LuxuryCardWhite,
        icon = {
            Icon(Icons.Default.Delete, contentDescription = null, tint = LuxuryError)
        },
        title = {
            Text(
                text = title,
                fontFamily = FontFamily.Serif,
                fontWeight = FontWeight.Bold,
                color = LuxuryInkPrimary
            )
        },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(6.dp)) {
                Text(text = message, color = LuxuryInkSecondary, style = MaterialTheme.typography.bodyMedium)
                Text(
                    text = "\"$itemTitle\"",
                    color = LuxuryInkPrimary,
                    fontWeight = FontWeight.Bold,
                    style = MaterialTheme.typography.bodyMedium
                )
            }
        },
        confirmButton = {
            Button(
                onClick = onConfirm,
                colors = ButtonDefaults.buttonColors(containerColor = LuxuryError, contentColor = LuxuryTextOnDark),
                shape = RoundedCornerShape(6.dp)
            ) {
                Text(s.deleteAction, fontWeight = FontWeight.Bold)
            }
        },
        dismissButton = {
            TextButton(onClick = onDismiss) {
                Text(s.cancel, color = LuxuryInkSecondary)
            }
        }
    )
}

@Composable
internal fun StudioInlineAlert(text: String, isError: Boolean) {
    Surface(
        color = if (isError) LuxuryError.copy(alpha = 0.1f) else LuxuryGoldSoftBg,
        shape = RoundedCornerShape(8.dp),
        border = BorderStroke(1.dp, if (isError) LuxuryError else LuxuryGold),
        modifier = Modifier.fillMaxWidth()
    ) {
        Text(
            text = text,
            color = if (isError) LuxuryError else LuxuryInkPrimary,
            style = MaterialTheme.typography.bodySmall.copy(fontWeight = FontWeight.Medium),
            modifier = Modifier.padding(12.dp)
        )
    }
}

private sealed interface PickedMediaResult {
    data class Success(val bytes: ByteArray, val fileName: String, val mimeType: String) : PickedMediaResult
    data class Failure(val message: String) : PickedMediaResult
}

private fun readUriMediaBytes(
    context: Context,
    uri: Uri,
    maxBytes: Long,
    defaultMime: String,
    defaultExt: String,
    prefix: String
): PickedMediaResult {
    return try {
        val resolver = context.contentResolver
        val mime = resolver.getType(uri)?.takeIf { it.isNotBlank() } ?: defaultMime
        var fileName: String? = null
        var fileSize = -1L
        resolver.query(uri, arrayOf(OpenableColumns.DISPLAY_NAME, OpenableColumns.SIZE), null, null, null)?.use { cursor ->
            if (cursor.moveToFirst()) {
                val nameIdx = cursor.getColumnIndex(OpenableColumns.DISPLAY_NAME)
                if (nameIdx >= 0) fileName = cursor.getString(nameIdx)
                val sizeIdx = cursor.getColumnIndex(OpenableColumns.SIZE)
                if (sizeIdx >= 0 && !cursor.isNull(sizeIdx)) fileSize = cursor.getLong(sizeIdx)
            }
        }
        val limitMb = maxBytes / (1024L * 1024L)
        if (fileSize > maxBytes) {
            return PickedMediaResult.Failure("File size exceeds the maximum allowed limit of $limitMb MB.")
        }
        val ext = when {
            mime.contains("png", ignoreCase = true) -> ".png"
            mime.contains("webp", ignoreCase = true) -> ".webp"
            mime.contains("gif", ignoreCase = true) -> ".gif"
            mime.contains("jpeg", ignoreCase = true) || mime.contains("jpg", ignoreCase = true) -> ".jpg"
            mime.contains("webm", ignoreCase = true) -> ".webm"
            mime.contains("quicktime", ignoreCase = true) -> ".mov"
            mime.contains("mp4", ignoreCase = true) -> ".mp4"
            else -> defaultExt
        }
        val safeName = fileName?.takeIf { it.contains('.') } ?: "${prefix}_${System.currentTimeMillis()}$ext"
        val bytes = resolver.openInputStream(uri)?.use { it.readBytes() }
            ?: return PickedMediaResult.Failure("Unable to read the selected file.")
        if (bytes.isEmpty()) {
            return PickedMediaResult.Failure("The selected file is empty.")
        }
        if (bytes.size.toLong() > maxBytes) {
            return PickedMediaResult.Failure("File size exceeds the maximum allowed limit of $limitMb MB.")
        }
        PickedMediaResult.Success(bytes = bytes, fileName = safeName, mimeType = mime)
    } catch (_: Exception) {
        PickedMediaResult.Failure("Unable to read the selected file.")
    }
}
