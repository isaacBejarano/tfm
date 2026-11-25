import { RedirectFunction, Route } from '@angular/router';

import { authAdminAndSuper } from '@app/auth/authorized-admin-or-super.guard';
import { authUser } from '@app/auth/authorized-user.guard';
import { authenticated } from '@auth/authenticated.guard';
import { Home } from '@home/home';

// TODO: review after Arquitecture of Information
type AppPathFragments = '' | 'rgpd' | 'cookies' | 'users' | 'agendas';
type AppPaths =
  // PUBLIC
  | '' // home
  | 'rgpd'
  | 'cookies'
  | 'copyright'
  | '**'
  // PRIVATE
  | 'users' // User List <- for role 'Admin' and 'Super' (inferior users listed)
  | 'users/:id' // CRUD by role of logged user upon profile
  | 'agendas' // Agendas for role 'User'
  | 'agendas/:id'; // CRUD for role 'User'
type AppRote = Omit<Route, 'path'> & {
  path: AppPaths;
  redirectTo?: AppPaths | RedirectFunction;
};
type AppRotes = AppRote[];
const title = 'Kübello';
const routes: AppRotes = [
  // PUBLIC -> TODO: allow SEO crowling by adding ActivatedRoute data custom flag "isCanonical" (app.ts)
  {
    title,
    path: '',
    pathMatch: 'full',
    component: Home, // eager --> it has the <login> and <signup> compo [+ logout() + pass recovery?]
    data: { isCanonical: true }, // only public routes!
  },
  {
    title: `${title} | RGPD`,
    path: 'rgpd',
    loadComponent: () => import('@rgpd/rgpd').then((m) => m.Rgpd), // lazy
    data: { isCanonical: true }, // only public routes!
  },
  {
    title: `${title} | Cookies`,
    path: 'cookies',
    loadComponent: () => import('@cookies/cookies').then((m) => m.Cookies), // lazy
    data: { isCanonical: true }, // only public routes!
  },
  {
    title: `${title} | Copyright`,
    path: 'copyright',
    loadComponent: () => import('@copyright/copyright').then((m) => m.Copyright), // lazy
    data: { isCanonical: true }, // only public routes!
  },
  //...
  // PRIVATE -> TODO: add route first fragment to 'robots.txt' to prevent SEO crowling .e.g. /user/, /admin/ (no child routes)
  {
    title: `${title} | Lista de Usuarios`,
    path: 'users',
    loadComponent: () => import('@user/user-list/user-list').then((m) => m.UserList), // lazy
    canActivate: [authenticated, authAdminAndSuper],
  },
  {
    title: `${title} | Perfil de Usuario`,
    path: 'users/:id',
    loadComponent: () => import('@user/user').then((m) => m.User), // lazy
    canActivate: [authenticated],
  },
  {
    title: `${title} | Nueva Agenda de Usuario`,
    path: 'agendas',
    loadComponent: () => import('@agenda/agenda-list/agenda-list').then((m) => m.AgendaList), // lazy
    canActivate: [authenticated, authUser],
  },
  // TODO: 1. unnecesary MSG from API don'¡t call Snackbar. e.g. municipality datasource fetched
  // TODO: 2. Dont' use alert. Use Snakcbar service!
  // TODO: 3. AGENDA NEW SELECT CITY + CDK optimized + filter out those without POI + future work POI ~600
  {
    title: `${title} | Agenda de Usuario`,
    path: 'agendas/:id',
    loadComponent: () => import('@agenda/agenda').then((m) => m.Agenda), // lazy
    canActivate: [authenticated, authUser],
  },
  //...
  // LAST!
  {
    path: '**',
    pathMatch: 'full',
    redirectTo: '', // wildcard to Home
  },
];
export { routes };
export type { AppPathFragments };
