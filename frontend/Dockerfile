FROM node:22-alpine AS derleme
WORKDIR /kaynak
COPY package.json package-lock.json ./
RUN npm ci
COPY . .
RUN npm run build

FROM nginx:alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=derleme /kaynak/dist /usr/share/nginx/html
