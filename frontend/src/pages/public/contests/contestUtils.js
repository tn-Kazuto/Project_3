export const DEFAULT_COVER_BY_TYPE = {
  RECIPE:
    'https://images.unsplash.com/photo-1551183053-bf91a1d81141?auto=format&fit=crop&w=1000&q=80',
  TIP:
    'https://images.unsplash.com/photo-1556910103-1c02745aae4d?auto=format&fit=crop&w=1000&q=80',
};

export const isContestEnded = (contest) =>
  !contest?.isActive || Boolean(contest?.hasWinner) || new Date(contest.endDate) < new Date();

export const getCountdownLabel = (endDate, ended) => {
  const end = new Date(endDate);
  if (Number.isNaN(end.getTime())) {
    return ended ? 'Concluded' : 'Open';
  }
  if (ended) {
    return `Concluded · ${end.toLocaleDateString()}`;
  }

  const diffMs = end.getTime() - Date.now();
  if (diffMs <= 0) {
    return 'Closing soon';
  }

  const totalHours = Math.floor(diffMs / (1000 * 60 * 60));
  const days = Math.floor(totalHours / 24);
  const hours = totalHours % 24;

  if (days > 0) {
    return `${days}d ${hours}h left`;
  }
  return `${Math.max(1, hours)}h left`;
};

export const extractPrizeHighlight = (description = '') => {
  if (!description) return null;
  const sentences = description.split(/(?<=[.!?])\s+/);
  const prizeSentence = sentences.find((sentence) =>
    /(winner|prize|award|receives|master set|cookware|1-on-1|class|\$\d+|\d+\s*(dollars|usd))/i.test(
      sentence
    )
  );
  return prizeSentence ? prizeSentence.trim() : null;
};

export const getContestStages = (startDate, ended) => {
  const hasStarted = new Date(startDate) <= new Date();
  return [
    {
      label: 'Entries',
      state: ended ? 'done' : hasStarted ? 'active' : 'upcoming',
    },
    {
      label: 'Voting',
      state: ended ? 'done' : hasStarted ? 'active' : 'upcoming',
    },
    {
      label: 'Winner',
      state: ended ? 'active' : 'upcoming',
    },
  ];
};

export const getJudgingCriteria = (contestType) => {
  if (contestType === 'TIP') {
    return [
      { name: 'Kitchen Practicality & Waste Reduction', weight: 40 },
      { name: 'Clarity & Reproducibility', weight: 30 },
      { name: 'Culinary Ingenuity', weight: 30 },
    ];
  }
  return [
    { name: 'Culinary Technique & Execution', weight: 40 },
    { name: 'Flavor Balance & Authenticity', weight: 35 },
    { name: 'Plating & Visual Elegance', weight: 25 },
  ];
};
