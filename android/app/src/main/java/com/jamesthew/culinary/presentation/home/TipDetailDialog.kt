package com.jamesthew.culinary.presentation.home

import android.content.Intent
import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.*
import androidx.compose.material3.*
import androidx.compose.runtime.Composable
import androidx.compose.runtime.remember
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.platform.LocalContext
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.i18n.LocalAppStrings
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.TipDto
import com.jamesthew.culinary.presentation.common.LuxuryBadge
import com.jamesthew.culinary.presentation.recipe.BlurredHiddenContent
import com.jamesthew.culinary.presentation.recipe.video.RecipeVideoPlayer
import com.jamesthew.culinary.presentation.recipe.video.parseRecipeVideo

@Composable
fun TipDetailDialog(
    tip: TipDto,
    onDismiss: () -> Unit
) {
    val s = LocalAppStrings.current
    val context = LocalContext.current
    val publishedDate = remember(tip.createdAt) { formatShortDate(tip.createdAt) }
    val videoSource = remember(tip.videoUrl) { parseRecipeVideo(tip.videoUrl) }

    ContestModalShell(
        eyebrow = s.tipModalEyebrow,
        title = tip.title,
        onDismiss = onDismiss,
        footer = {
            Row(
                modifier = Modifier.fillMaxWidth(),
                horizontalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                OutlinedButton(
                    onClick = {
                        val sendIntent = Intent(Intent.ACTION_SEND).apply {
                            putExtra(
                                Intent.EXTRA_TEXT,
                                "${tip.title} — ${tip.authorName} (James Thew Culinary)"
                            )
                            type = "text/plain"
                        }
                        context.startActivity(Intent.createChooser(sendIntent, s.tipShareAction))
                    },
                    modifier = Modifier.weight(1f).height(44.dp),
                    shape = RoundedCornerShape(8.dp),
                    border = BorderStroke(1.dp, LuxuryGoldDark)
                ) {
                    Icon(Icons.Default.Share, contentDescription = null, tint = LuxuryGoldDark, modifier = Modifier.size(16.dp))
                    Spacer(modifier = Modifier.width(6.dp))
                    Text(s.tipShareAction, color = LuxuryCharcoal, fontWeight = FontWeight.Bold, fontSize = 13.sp)
                }
                Button(
                    onClick = onDismiss,
                    modifier = Modifier.weight(1f).height(44.dp),
                    shape = RoundedCornerShape(8.dp),
                    colors = ButtonDefaults.buttonColors(
                        containerColor = LuxuryCharcoal,
                        contentColor = LuxuryTextOnDark
                    )
                ) {
                    Text(s.close, fontWeight = FontWeight.Bold, fontSize = 13.sp)
                }
            }
        }
    ) {
        // Metadata & Author Summary Card
        Surface(
            color = LuxuryGoldSoftBg,
            shape = RoundedCornerShape(10.dp),
            border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.65f)),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(
                modifier = Modifier.padding(14.dp),
                verticalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.SpaceBetween,
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Text(
                        text = (tip.categoryName?.takeIf { it.isNotBlank() } ?: s.tipCategoryDefault).uppercase(),
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            fontWeight = FontWeight.Bold,
                            letterSpacing = 1.sp
                        )
                    )
                    LuxuryBadge(
                        text = if (tip.isFree) s.freeLabel else s.vipMembersLabel,
                        isVip = !tip.isFree
                    )
                }

                HorizontalDivider(color = LuxuryGold.copy(alpha = 0.35f))

                Row(
                    modifier = Modifier.fillMaxWidth(),
                    horizontalArrangement = Arrangement.spacedBy(16.dp),
                    verticalAlignment = Alignment.CenterVertically
                ) {
                    Row(
                        verticalAlignment = Alignment.CenterVertically,
                        horizontalArrangement = Arrangement.spacedBy(6.dp)
                    ) {
                        Icon(Icons.Default.Person, contentDescription = null, tint = LuxuryGoldDark, modifier = Modifier.size(16.dp))
                        Text(
                            text = "${s.tipAuthorPrefix}: ${tip.authorName}",
                            style = MaterialTheme.typography.bodySmall.copy(
                                color = LuxuryInkPrimary,
                                fontWeight = FontWeight.SemiBold
                            )
                        )
                    }
                    if (publishedDate != null) {
                        Row(
                            verticalAlignment = Alignment.CenterVertically,
                            horizontalArrangement = Arrangement.spacedBy(5.dp)
                        ) {
                            Icon(Icons.Default.CalendarToday, contentDescription = null, tint = LuxuryGoldDark, modifier = Modifier.size(14.dp))
                            Text(
                                text = "${s.tipPublishedPrefix}: $publishedDate",
                                style = MaterialTheme.typography.bodySmall.copy(color = LuxuryInkSecondary)
                            )
                        }
                    }
                }
            }
        }

        // Optional Video Demonstration
        if (videoSource != null && !tip.isLocked) {
            Surface(
                color = LuxuryCardWhite,
                shape = RoundedCornerShape(10.dp),
                border = BorderStroke(1.dp, LuxuryBorderLight),
                modifier = Modifier.fillMaxWidth()
            ) {
                Column(
                    modifier = Modifier.padding(14.dp),
                    verticalArrangement = Arrangement.spacedBy(8.dp)
                ) {
                    Text(
                        text = s.tipVideoHeading,
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            fontWeight = FontWeight.Bold,
                            letterSpacing = 1.sp
                        )
                    )
                    RecipeVideoPlayer(
                        source = videoSource,
                        modifier = Modifier
                            .fillMaxWidth()
                            .aspectRatio(16f / 9f)
                    )
                }
            }
        }

        // Main Technique & Explanation Card
        Surface(
            color = LuxuryCardWhite,
            shape = RoundedCornerShape(10.dp),
            border = BorderStroke(1.dp, LuxuryBorderLight),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(
                modifier = Modifier.padding(16.dp),
                verticalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                Row(
                    verticalAlignment = Alignment.CenterVertically,
                    horizontalArrangement = Arrangement.spacedBy(6.dp)
                ) {
                    Icon(Icons.Default.Lightbulb, contentDescription = null, tint = LuxuryGoldDark, modifier = Modifier.size(16.dp))
                    Text(
                        text = s.tipTechniqueHeading,
                        style = MaterialTheme.typography.labelSmall.copy(
                            color = LuxuryGoldDark,
                            fontWeight = FontWeight.Bold,
                            letterSpacing = 1.sp
                        )
                    )
                }

                HorizontalDivider(color = LuxuryBorderLight)

                Text(
                    text = tip.content.ifBlank { "Exclusive culinary technique from Chef James Thew." },
                    style = MaterialTheme.typography.bodyLarge.copy(
                        color = LuxuryInkPrimary,
                        lineHeight = 25.sp
                    )
                )

                if (tip.isLocked) {
                    BlurredHiddenContent(
                        numbered = false,
                        placeholderLines = listOf(
                            "Maintain resting temperature stability before folding cold cultured butter off direct flame.",
                            "Balance natural acidity and aromatic herbs just prior to plating so volatile oils stay bright.",
                            "Test glaze viscosity on the back of a chilled spoon before finishing the dish."
                        )
                    )
                }
            }
        }

        // Atelier Takeaway Card
        Surface(
            color = LuxuryCharcoal,
            shape = RoundedCornerShape(10.dp),
            border = BorderStroke(1.dp, LuxuryGold.copy(alpha = 0.6f)),
            modifier = Modifier.fillMaxWidth()
        ) {
            Column(
                modifier = Modifier.padding(14.dp),
                verticalArrangement = Arrangement.spacedBy(6.dp)
            ) {
                Text(
                    text = s.tipKitchenTakeawayHeading,
                    style = MaterialTheme.typography.labelSmall.copy(
                        color = LuxuryGoldLight,
                        fontWeight = FontWeight.Bold,
                        letterSpacing = 1.1.sp
                    )
                )
                Text(
                    text = if (tip.isFree) s.tipTakeawayFree else s.tipTakeawayVip,
                    style = MaterialTheme.typography.bodySmall.copy(
                        fontFamily = FontFamily.Serif,
                        color = LuxuryTextOnDark,
                        lineHeight = 20.sp
                    )
                )
            }
        }
    }
}
