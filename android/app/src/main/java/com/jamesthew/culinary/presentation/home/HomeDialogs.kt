package com.jamesthew.culinary.presentation.home

import androidx.compose.foundation.layout.*
import androidx.compose.foundation.rememberScrollState
import androidx.compose.foundation.text.KeyboardOptions
import androidx.compose.foundation.verticalScroll
import androidx.compose.material3.*
import androidx.compose.runtime.*
import androidx.compose.ui.Modifier
import androidx.compose.ui.text.font.FontFamily
import androidx.compose.ui.text.font.FontWeight
import androidx.compose.ui.text.input.KeyboardType
import androidx.compose.ui.text.input.PasswordVisualTransformation
import androidx.compose.ui.unit.dp
import com.jamesthew.culinary.core.theme.*
import com.jamesthew.culinary.data.remote.model.*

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
