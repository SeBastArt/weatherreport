# Install dependencies only when needed
FROM node:18-alpine AS deps
RUN apk add --no-cache libc6-compat
WORKDIR /app
# Install dependencies based on the preferred package manager
COPY package.json package-lock.json* ./
RUN npm ci

# Rebuild the source code only when needed
FROM node:18-alpine AS builder
WORKDIR /app
COPY --from=deps /app/node_modules ./node_modules
COPY . .

# Set build-time environment variable - will come from docker-compose args
ARG NEXT_PUBLIC_BACKEND_API_URL
ENV NEXT_PUBLIC_BACKEND_API_URL=$NEXT_PUBLIC_BACKEND_API_URL

# Build the application
RUN npm run build

# Production image, copy all the files and run next
FROM node:18-alpine AS runner
WORKDIR /app

ENV NODE_ENV=production

RUN addgroup --system --gid 1001 nodejs
RUN adduser --system --uid 1001 nextjs

# Copy the built application
COPY --from=builder /app/public ./public

# Automatically leverage output traces to reduce image size
COPY --from=builder --chown=nextjs:nodejs /app/.next/standalone ./
COPY --from=builder --chown=nextjs:nodejs /app/.next/static ./.next/static

# Create startup script that replaces config at runtime
RUN echo '#!/bin/sh' > /start.sh && \
    echo 'sed -i "s|PLACEHOLDER_BACKEND_URL|${NEXT_PUBLIC_BACKEND_API_URL:-http://localhost:5002}|g" /app/public/config.js' >> /start.sh && \
    echo 'exec "$@"' >> /start.sh && \
    chmod +x /start.sh && \
    chown nextjs:nodejs /start.sh

# Give nextjs user write access to public directory for config.js
RUN chown -R nextjs:nodejs /app/public

USER nextjs

EXPOSE 3000

ENV PORT=3000

ENTRYPOINT ["/start.sh"]
CMD ["node", "server.js"]
