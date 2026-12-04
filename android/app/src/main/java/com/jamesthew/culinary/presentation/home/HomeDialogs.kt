package com.jamesthew.culinary.presentation.home

import androidx.compose.foundation.BorderStroke
import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.shape.RoundedCornerShape
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material.icons.Icons
import androidx.compose.material.icons.filled.ThumbUp
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Alignment
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.unit.dp
import androidx.compose.ui.unit.sp
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.*

@Composable
fun SubmitContestEntryDialog(
    contest: ContestDto,
    isAuthenticated: Boolean,
    onDismiss: () -> Unit,
    onSubmit: (SubmitContestEntryRequest) -> Unit
) {
    var title by remember { mutableStateOf("") }
    var ingredients by remember { mutableStateOf("") }
    var procedure by remember { mutableStateOf("") }
    var tipContent by remember { mutableStateOf("") }
    var guestName by remember { mutableStateOf("") }
    var guestEmail by remember { mutableStateOf("") }

    val isRecipe = !contest.contestType.equals("TIP", ignoreCase = true)

    AlertDialog(
        onDismissRequest = onDismiss,
        containerColor = LuxuryCardWhite,
        title = {
            Column {
                Text("ENTER CONTEST", style = MaterialTheme.typography.labelSmall, color = LuxuryGoldDark)
                Text(contest.title, fontFamily = FontFamily.Serif, color = LuxuryInkPrimary)
            }
        },
        text = {
            Column(
                modifier = Modifier.verticalScroll(rememberScrollState()),
                verticalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                OutlinedTextField(
                    value = title,
                    onValueChange = { title = it },
                    label = { Text("Submission Title *") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                if (!isAuthenticated) {
                    OutlinedTextField(
                        value = guestName,
                        onValueChange = { guestName = it },
                        label = { Text("Your Name *") },
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                    OutlinedTextField(
                        value = guestEmail,
                        onValueChange = { guestEmail = it },
                        label = { Text("Your Email *") },
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                }
                if (isRecipe) {
                    OutlinedTextField(
                        value = ingredients,
                        onValueChange = { ingredients = it },
                        label = { Text("Ingredients *") },
                        minLines = 2,
                        modifier = Modifier.fillMaxWidth()
                    )
                    OutlinedTextField(
                        value = procedure,
                        onValueChange = { procedure = it },
                        label = { Text("Cooking Procedure *") },
                        minLines = 3,
                        modifier = Modifier.fillMaxWidth()
                    )
                } else {
                    OutlinedTextField(
                        value = tipContent,
                        onValueChange = { tipContent = it },
                        label = { Text("Culinary Tip Content *") },
                        minLines = 3,
                        modifier = Modifier.fillMaxWidth()
                    )
                }
            }
        },
        confirmButton = {
            Button(
                enabled = title.isNotBlank() && (if (isRecipe) ingredients.isNotBlank() && procedure.isNotBlank() else tipContent.isNotBlank()),
                onClick = {
                    onSubmit(
                        SubmitContestEntryRequest(
                            title = title.trim(),
                            ingredients = if (isRecipe) ingredients.trim() else null,
                            cookingProcedure = if (isRecipe) procedure.trim() else null,
                            tipContent = if (!isRecipe) tipContent.trim() else null,
                            guestName = if (!isAuthenticated) guestName.trim() else null,
                            guestEmail = if (!isAuthenticated) guestEmail.trim() else null
                        )
                    )
                },
                colors = ButtonDefaults.buttonColors(containerColor = LuxuryCharcoal, contentColor = LuxuryTextOnDark)
            ) {
                Text("Submit Entry")
            }
        },
        dismissButton = {
            TextButton(onClick = onDismiss) { Text("Cancel", color = LuxuryInkSecondary) }
        }
    )
}

@Composable
fun CommunityVotingDialog(
    contest: ContestDto,
    entries: List<ContestEntryDto>,
    isLoading: Boolean,
    isAuthenticated: Boolean,
    onDismiss: () -> Unit,
    onVote: (entryId: Int, guestEmail: String?) -> Unit
) {
    var guestEmail by remember { mutableStateOf("") }

    AlertDialog(
        onDismissRequest = onDismiss,
        containerColor = LuxuryCardWhite,
        title = {
            Column {
                Text("COMMUNITY VOTING", style = MaterialTheme.typography.labelSmall, color = LuxuryGoldDark)
                Text(contest.title, fontFamily = FontFamily.Serif, color = LuxuryInkPrimary)
            }
        },
        text = {
            Column(
                modifier = Modifier.verticalScroll(rememberScrollState()),
                verticalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                if (!isAuthenticated) {
                    OutlinedTextField(
                        value = guestEmail,
                        onValueChange = { guestEmail = it },
                        label = { Text("Your Email to Vote") },
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                }
                if (isLoading) {
                    Box(modifier = Modifier.fillMaxWidth().padding(24.dp), contentAlignment = Alignment.Center) {
                        CircularProgressIndicator(color = LuxuryGoldDark)
                    }
                } else if (entries.isEmpty()) {
                    Text("No community entries yet for this contest.", color = LuxuryInkSecondary)
                } else {
                    entries.forEach { entry ->
                        Surface(
                            color = LuxuryAlabaster,
                            shape = RoundedCornerShape(8.dp),
                            border = BorderStroke(1.dp, LuxuryBorderLight),
                            modifier = Modifier.fillMaxWidth()
                        ) {
                            Row(
                                modifier = Modifier.padding(12.dp),
                                verticalAlignment = Alignment.CenterVertically
                            ) {
                                Column(modifier = Modifier.weight(1f)) {
                                    Text(
                                        text = entry.title,
                                        style = MaterialTheme.typography.titleSmall.copy(
                                            fontFamily = FontFamily.Serif,
                                            color = LuxuryInkPrimary,
                                            fontWeight = FontWeight.Bold
                                        )
                                    )
                                    Text(
                                        text = "By ${entry.displayAuthor} · ${entry.voteCount} votes",
                                        style = MaterialTheme.typography.bodySmall,
                                        color = LuxuryInkSecondary
                                    )
                                }
                                Button(
                                    onClick = { onVote(entry.entryId, guestEmail.trim().ifBlank { null }) },
                                    enabled = !entry.hasUserVoted && (isAuthenticated || guestEmail.isNotBlank()),
                                    contentPadding = PaddingValues(horizontal = 10.dp, vertical = 4.dp),
                                    colors = ButtonDefaults.buttonColors(
                                        containerColor = if (entry.hasUserVoted) LuxurySuccess else LuxuryCharcoal,
                                        contentColor = LuxuryTextOnDark
                                    )
                                ) {
                                    Icon(Icons.Default.ThumbUp, contentDescription = null, modifier = Modifier.size(14.dp))
                                    Spacer(modifier = Modifier.width(4.dp))
                                    Text(if (entry.hasUserVoted) "Voted" else "Vote", fontSize = 11.sp)
                                }
                            }
                        }
                    }
                }
            }
        },
        confirmButton = {
            TextButton(onClick = onDismiss) { Text("Close", color = LuxuryCharcoal, fontWeight = FontWeight.Bold) }
        }
    )
}

@Composable
fun AccountAndPasswordDialog(
    initialFullName: String,
    initialPhone: String,
    onDismiss: () -> Unit,
    onSaveProfile: (fullName: String, phone: String?) -> Unit,
    onChangePassword: (currentPassword: String, newPassword: String) -> Unit
) {
    var selectedTab by remember { mutableIntStateOf(0) }
    var fullName by remember { mutableStateOf(initialFullName) }
    var phone by remember { mutableStateOf(initialPhone) }
    var currentPassword by remember { mutableStateOf("") }
    var newPassword by remember { mutableStateOf("") }

    AlertDialog(
        onDismissRequest = onDismiss,
        containerColor = LuxuryCardWhite,
        title = {
            Text(
                text = "Account & Password",
                fontFamily = FontFamily.Serif,
                color = LuxuryInkPrimary
            )
        },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(12.dp)) {
                TabRow(
                    selectedTabIndex = selectedTab,
                    containerColor = LuxuryCardWhite,
                    contentColor = LuxuryGoldDark
                ) {
                    Tab(
                        selected = selectedTab == 0,
                        onClick = { selectedTab = 0 },
                        text = { Text("Profile", fontWeight = FontWeight.SemiBold) }
                    )
                    Tab(
                        selected = selectedTab == 1,
                        onClick = { selectedTab = 1 },
                        text = { Text("Password", fontWeight = FontWeight.SemiBold) }
                    )
                }

                if (selectedTab == 0) {
                    OutlinedTextField(
                        value = fullName,
                        onValueChange = { fullName = it },
                        label = { Text("Full Name *") },
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                    OutlinedTextField(
                        value = phone,
                        onValueChange = { phone = it },
                        label = { Text("Phone") },
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Phone),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                } else {
                    OutlinedTextField(
                        value = currentPassword,
                        onValueChange = { currentPassword = it },
                        label = { Text("Current Password *") },
                        visualTransformation = PasswordVisualTransformation(),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                    OutlinedTextField(
                        value = newPassword,
                        onValueChange = { newPassword = it },
                        label = { Text("New Password (min 6 chars) *") },
                        visualTransformation = PasswordVisualTransformation(),
                        singleLine = true,
                        modifier = Modifier.fillMaxWidth()
                    )
                }
            }
        },
        confirmButton = {
            if (selectedTab == 0) {
                Button(
                    enabled = fullName.isNotBlank(),
                    onClick = { onSaveProfile(fullName.trim(), phone.trim().ifBlank { null }) },
                    colors = ButtonDefaults.buttonColors(containerColor = LuxuryCharcoal, contentColor = LuxuryTextOnDark)
                ) { Text("Save Profile") }
            } else {
                Button(
                    enabled = currentPassword.isNotBlank() && newPassword.length >= 6,
                    onClick = { onChangePassword(currentPassword, newPassword) },
                    colors = ButtonDefaults.buttonColors(containerColor = LuxuryCharcoal, contentColor = LuxuryTextOnDark)
                ) { Text("Update Password") }
            }
        },
        dismissButton = { TextButton(onClick = onDismiss) { Text("Cancel") } }
    )
}

@Composable
fun EditProfileDialog(
    initialFullName: String,
    initialPhone: String,
    onDismiss: () -> Unit,
    onSave: (String, String?) -> Unit
) {
    var fullName by remember { mutableStateOf(initialFullName) }
    var phone by remember { mutableStateOf(initialPhone) }

    AlertDialog(
        onDismissRequest = onDismiss,
        containerColor = LuxuryCardWhite,
        title = { Text("Edit Profile", fontFamily = FontFamily.Serif, color = LuxuryInkPrimary) },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                OutlinedTextField(
                    value = fullName,
                    onValueChange = { fullName = it },
                    label = { Text("Full Name *") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                OutlinedTextField(
                    value = phone,
                    onValueChange = { phone = it },
                    label = { Text("Phone Number") },
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
            }
        },
        confirmButton = {
            Button(
                enabled = fullName.isNotBlank(),
                onClick = { onSave(fullName.trim(), phone.trim().ifBlank { null }) },
                colors = ButtonDefaults.buttonColors(containerColor = LuxuryCharcoal, contentColor = LuxuryTextOnDark)
            ) { Text("Save") }
        },
        dismissButton = { TextButton(onClick = onDismiss) { Text("Cancel") } }
    )
}

@Composable
fun ChangePasswordDialog(
    onDismiss: () -> Unit,
    onSubmit: (currentPassword: String, newPassword: String) -> Unit
) {
    var current by remember { mutableStateOf("") }
    var next by remember { mutableStateOf("") }

    AlertDialog(
        onDismissRequest = onDismiss,
        containerColor = LuxuryCardWhite,
        title = { Text("Change Password", fontFamily = FontFamily.Serif, color = LuxuryInkPrimary) },
        text = {
            Column(verticalArrangement = Arrangement.spacedBy(10.dp)) {
                OutlinedTextField(
                    value = current,
                    onValueChange = { current = it },
                    label = { Text("Current Password *") },
                    visualTransformation = PasswordVisualTransformation(),
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                OutlinedTextField(
                    value = next,
                    onValueChange = { next = it },
                    label = { Text("New Password (min 6 chars) *") },
                    visualTransformation = PasswordVisualTransformation(),
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
            }
        },
        confirmButton = {
            Button(
                enabled = current.isNotBlank() && next.length >= 6,
                onClick = { onSubmit(current, next) },
                colors = ButtonDefaults.buttonColors(containerColor = LuxuryCharcoal, contentColor = LuxuryTextOnDark)
            ) { Text("Update") }
        },
        dismissButton = { TextButton(onClick = onDismiss) { Text("Cancel") } }
    )
}

@Composable
fun RenewSubscriptionDialog(
    onDismiss: () -> Unit,
    onRenew: (RenewSubscriptionRequest) -> Unit
) {
    var plan by remember { mutableStateOf("YEARLY") }
    var holder by remember { mutableStateOf("") }
    var number by remember { mutableStateOf("") }
    var expiry by remember { mutableStateOf("12/28") }
    var cvv by remember { mutableStateOf("") }

    AlertDialog(
        onDismissRequest = onDismiss,
        containerColor = LuxuryCardWhite,
        title = { Text("Renew VIP Membership", fontFamily = FontFamily.Serif, color = LuxuryInkPrimary) },
        text = {
            Column(
                modifier = Modifier.verticalScroll(rememberScrollState()),
                verticalArrangement = Arrangement.spacedBy(10.dp)
            ) {
                Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                    FilterChip(
                        selected = plan == "MONTHLY",
                        onClick = { plan = "MONTHLY" },
                        label = { Text("Monthly ($10)") }
                    )
                    FilterChip(
                        selected = plan == "YEARLY",
                        onClick = { plan = "YEARLY" },
                        label = { Text("Yearly ($100)") }
                    )
                }
                OutlinedTextField(value = holder, onValueChange = { holder = it }, label = { Text("Cardholder Name *") }, singleLine = true, modifier = Modifier.fillMaxWidth())
                OutlinedTextField(
                    value = number,
                    onValueChange = { number = it },
                    label = { Text("Card Number *") },
                    keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.Number),
                    singleLine = true,
                    modifier = Modifier.fillMaxWidth()
                )
                Row(horizontalArrangement = Arrangement.spacedBy(8.dp)) {
                    OutlinedTextField(value = expiry, onValueChange = { expiry = it }, label = { Text("MM/YY") }, singleLine = true, modifier = Modifier.weight(1f))
                    OutlinedTextField(
                        value = cvv,
                        onValueChange = { cvv = it },
                        label = { Text("CVV") },
                        keyboardOptions = KeyboardOptions(keyboardType = KeyboardType.NumberPassword),
                        singleLine = true,
                        modifier = Modifier.weight(1f)
                    )
                }
            }
        },
        confirmButton = {
            Button(
                enabled = holder.isNotBlank() && number.isNotBlank() && expiry.isNotBlank() && cvv.isNotBlank(),
                onClick = {
                    onRenew(
                        RenewSubscriptionRequest(
                            planType = plan,
                            cardHolderName = holder.trim(),
                            cardNumber = number.trim(),
                            expiryDate = expiry.trim(),
                            cvv = cvv.trim()
                        )
                    )
                },
                colors = ButtonDefaults.buttonColors(containerColor = LuxuryCharcoal, contentColor = LuxuryTextOnDark)
            ) { Text("Renew Now") }
        },
        dismissButton = { TextButton(onClick = onDismiss) { Text("Cancel") } }
    )
}
