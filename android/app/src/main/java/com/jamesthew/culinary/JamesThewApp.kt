package com.jamesthew.culinary

import android.app.Application
import com.jamesthew.culinary.core.notifications.JamesThewFirebaseMessagingService
import dagger.hilt.android.HiltAndroidApp

@HiltAndroidApp
class JamesThewApp : Application() {
    override fun onCreate() {
        super.onCreate()
        JamesThewFirebaseMessagingService.ensureChannel(this)
    }
}

