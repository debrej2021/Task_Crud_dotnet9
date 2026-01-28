# ============================
# BUILD STAGE
# ============================
FROM node:20-alpine AS build

WORKDIR /app

# Copy dependency definitions first (for Docker cache)
COPY package.json package-lock.json ./

RUN npm install

# Copy the rest of the Angular app
COPY . .

# Build Angular app (production)
RUN npm run build -- --configuration production

# ============================
# RUNTIME STAGE
# ============================
FROM nginx:alpine

# Remove default nginx static files
RUN rm -rf /usr/share/nginx/html/*

# Copy Angular build output to nginx
COPY --from=build /app/dist/task-tracker-client /usr/share/nginx/html

EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
