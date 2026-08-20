import { motion } from 'framer-motion';
import { Link } from 'react-router-dom';
import { FiLayers, FiShield, FiClock } from 'react-icons/fi';

export function HomePage() {
  return (
    <main className="page page-home">
      <motion.div
        initial={{ opacity: 0, y: 20 }}
        animate={{ opacity: 1, y: 0 }}
        transition={{ duration: 0.55, ease: 'easeOut' }}
        className="hero"
      >
        <div className="hero__badge">SyncVault</div>
        <h1>Modern file sync with secure cloud auth.</h1>
        <p>Get a seamless desktop-to-server sync experience with built-in login, refresh tokens, and live file update polling.</p>
        <div className="hero-actions">
          <Link className="button button-primary" to="/login">Sign in</Link>
          <Link className="button button-secondary" to="/register">Create account</Link>
        </div>
      </motion.div>

      <section className="feature-grid">
        <FeatureCard icon={<FiShield />} title="Secure auth" description="JWT-based login, refresh tokens, and protected sync requests." />
        <FeatureCard icon={<FiLayers />} title="Sync architecture" description="Client polls pending jobs and uploads file changes automatically." />
        <FeatureCard icon={<FiClock />} title="Continuous sync" description="Background workers keep file state properly tracked and refreshed." />
      </section>
    </main>
  );
}

function FeatureCard({ icon, title, description }) {
  return (
    <motion.article
      className="feature-card"
      whileHover={{ y: -6, scale: 1.01 }}
      transition={{ duration: 0.24 }}
    >
      <div className="feature-card__icon">{icon}</div>
      <h3>{title}</h3>
      <p>{description}</p>
    </motion.article>
  );
}
