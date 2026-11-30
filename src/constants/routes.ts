/**
 * Where "Enter Dashboard" goes. Set VITE_DASHBOARD_URL in a .env.local file
 * (or replace this with a router path once routing is added).
 * Empty string = preview mode: the overlay shows a "Back" button instead.
 */
export const DASHBOARD_URL: string = import.meta.env.VITE_DASHBOARD_URL ?? ''

/** How long the "Opening your dashboard…" overlay shows before navigating. */
export const OVERLAY_DURATION_MS = 1500
