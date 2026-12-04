
import { Routes } from '@angular/router';
import { Inicio } from './Paginas/inicio/inicio';
import { DetalhesReceita } from './Paginas/detalhes-receita/detalhes-receita';
import { Login } from './Paginas/login/login';
import { Registo } from './Paginas/registo/registo';
import { AreaPessoal } from './Paginas/area-pessoal/area-pessoal';
import { Favoritos } from './Paginas/favoritos/favoritos';
import { SubmeterReceita } from './Paginas/submeter-receita/submeter-receita';
import { ReceitasPendentes } from './Paginas/back-office/receitas-pendentes/receitas-pendentes';
import { MinhaConta } from './Paginas/minha-conta/minha-conta';
import { UtilizadoresBloqueados } from './Paginas/back-office/utilizadores-bloqueados/utilizadores-bloqueados';
import { PainelAdmin } from './Paginas/back-office/painel-admin/painel-admin';
import { TodasReceitas } from './Paginas/back-office/todas-receitas/todas-receitas';

export const routes: Routes = [
  {
    path: '',
    component: Inicio
  },
  {
    path: 'receitas/:id',
    component: DetalhesReceita
  },
  {
    path: 'login',
    component: Login
  },
  {
    path: 'registo',
    component: Registo
  },
  {
    path: 'area-pessoal',
    component: AreaPessoal
  },
  {
    path: 'favoritos',
    component: Favoritos
  },
  {
    path: 'submeter-receita',
    component: SubmeterReceita
  },
  {
    path: 'back-office/receitas-pendentes',
    component: ReceitasPendentes
  },
  {
    path: 'back-office/utilizadores-bloqueados',
    component: UtilizadoresBloqueados
  },
  {
    path: 'minha-conta',
    component: MinhaConta
  },
  {
  path: 'back-office',
  component: PainelAdmin
  },
  { 
    path: 'back-office/todas-receitas', component: TodasReceitas 
  },
  {
    path: '**',
    redirectTo: ''
  }
];
