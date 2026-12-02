import React from 'react';
import { Link } from 'react-router-dom';

const formatDate = (value) => {
  if (!value) return '';
  const date = new Date(value);
  return Number.isNaN(date.getTime()) ? '' : date.toLocaleDateString();
};

export const HomeCompetitiveArenaSection = ({ contests = [], announcements = [], loading = false }) => {
  return (
    <section
      className="hp-section hp-section--dark hp-arena field-charcoal"
      aria-labelledby="home-contests"
    >
      <div className="container">
        <div className="hp-arena__grid">
          <div data-reveal>
            <div className="roman-numeral mb-2" style={{ color: 'var(--dp-color-accent)' }}>
              IV &middot; COMPETITIVE ARENA
            </div>
            <h2 id="home-contests" className="hp-title hp-title--light hp-section__title">
              Culinary Contests
            </h2>
            <p className="hp-lead hp-lead--light" style={{ marginTop: '1rem' }}>
              Competitive culinary challenges open to members and guests. Submit your original dishes
              to be judged by Chef James Thew.
            </p>
            <Link
              to="/contests"
              className="btn btn-warning text-white fw-bold px-4 mt-3"
              style={{ letterSpacing: '0.16em' }}
            >
              Explore All Competitions
            </Link>
          </div>

          <div className="hp-contest-list" data-reveal>
            {loading ? (
              <div className="hp-arena__ghost" role="status">Preparing the competitive arena…</div>
            ) : contests.length > 0 ? (
              contests.map((contest) => (
                <article className="hp-contest-card" key={contest.contestId}>
                  <div className="hp-contest-card__top">
                    <span className="hp-chip hp-chip--gold">{contest.contestType} Contest</span>
                    <span className="hp-chip hp-chip--live">Active Now</span>
                  </div>
                  <h3 className="hp-contest-card__title">{contest.title}</h3>
                  <p className="hp-contest-card__desc">{contest.description}</p>
                  <div className="hp-contest-card__foot">
                    <span>Deadline: {formatDate(contest.endDate)}</span>
                    <Link to={`/contests/${contest.contestId}`} className="hp-link hp-link--light">
                      Submit Entry
                    </Link>
                  </div>
                </article>
              ))
            ) : (
              <div className="hp-arena__ghost" role="status">
                New contests will be announced soon by Chef James.
              </div>
            )}
          </div>
        </div>

        <div className="hp-arena__divider">
          <div className="hp-section__head" data-reveal>
            <div>
              <div className="roman-numeral mb-1" style={{ color: 'var(--dp-color-accent)' }}>
                V &middot; HALL OF FAME
              </div>
              <h3 className="hp-title hp-title--light" style={{ fontSize: '1.85rem' }}>
                Contest Winner Announcements
              </h3>
            </div>
            <Link to="/announcements" className="hp-link hp-link--light">
              All Announcements
            </Link>
          </div>

          <div className="hp-gazette-grid">
            {announcements.length > 0 ? (
              announcements.map((announcement) => (
                <article className="hp-gazette-card" key={announcement.announcementId} data-reveal>
                  <span className="hp-gazette-card__tag">Winner Declaration</span>
                  <h4 className="hp-gazette-card__title">{announcement.title}</h4>
                  <p className="hp-gazette-card__body">{announcement.content}</p>
                  <div className="hp-gazette-card__date">
                    Published: {formatDate(announcement.publishedAt)}
                  </div>
                </article>
              ))
            ) : (
              <div className="hp-arena__ghost" role="status">
                Check back soon for the latest contest winners!
              </div>
            )}
          </div>
        </div>
      </div>
    </section>
  );
};

export default HomeCompetitiveArenaSection;
