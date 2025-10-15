export const middlewares = {}

export function addMiddleware(middleware,key)
{
    middlewares[key] = middleware
}

export default function getMiddlewares() {
    return Object.values(middlewares)
}