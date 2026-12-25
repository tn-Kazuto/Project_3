import React from 'react';
import { getVideoEmbed } from '../../../utils/recipeVideo';
import { getSafeMediaUrl } from '../../../utils/safeUrl';

const BROADCAST_LABELS = {
  VIDEO: 'CHEF MASTERCLASS BROADCAST',
  LIVESHOW: 'LIVE STREAM ARCHIVE',
  TALKSHOW: 'CULINARY TALKSHOW SCREENING',
};

export const RecipeVideoPlayer = ({ recipe }) => {
  const embed = getVideoEmbed(recipe.videoUrl);

  return (
    <div className="mb-5">
      <div className="d-flex align-items-center justify-content-between mb-2">
        <div className="roman-numeral" style={{ fontSize: '0.85rem' }}>
          {BROADCAST_LABELS[recipe.contentType] || 'RECIPE INSTRUCTION VIDEO'}
        </div>
        <span
          className="badge font-monospace text-uppercase"
          style={{ backgroundColor: 'var(--dp-color-field)', color: 'var(--dp-color-accent)', borderRadius: 0 }}
        >
          {recipe.contentType === 'ARTICLE' ? 'ARTICLE + VIDEO' : recipe.contentType || 'VIDEO'} FORMAT
        </span>
      </div>
      <div
        className="ratio ratio-16x9 shadow-sm"
        style={{
          border: '2px solid var(--dp-color-accent)',
          backgroundColor: 'var(--dp-color-field)',
        }}
      >
        {!embed ? (
          <p className="m-0 p-3 text-white" role="alert">This video link is unavailable. Please contact the recipe author.</p>
        ) : embed.type === 'video' ? (
          <video
            controls
            playsInline
            preload="metadata"
            poster={getSafeMediaUrl(recipe.thumbnailUrl) || getSafeMediaUrl(recipe.imageUrl) || undefined}
            className="w-100 h-100"
          >
            <source src={embed.src} type={embed.mimeType} />
            Your browser does not support the video tag.
          </video>
        ) : (
          <iframe
            src={embed.src}
            title={recipe.title}
            loading="lazy"
            referrerPolicy="strict-origin-when-cross-origin"
            allow="accelerometer; autoplay; clipboard-write; encrypted-media; gyroscope; picture-in-picture"
            allowFullScreen
          ></iframe>
        )}
      </div>
    </div>
  );
};

export default RecipeVideoPlayer;
