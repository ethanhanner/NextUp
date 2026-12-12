export const ApiEndpoints = {
    games: 'games',
    account: {
        login: 'account/login',
        logout: 'account/logout',
        register: 'account/register',
        refreshToken: 'account/refresh-token'
    },
    admin: {
        ratings: {
            getAll: 'admin/get-age-ratings',
            add: 'admin/add-age-rating',
            edit: (id: number) => `admin/age-ratings/${id}`
        }
    }
}