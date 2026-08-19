import { Routes } from '@angular/router';
import { ListaProdutos } from './components/lista-produtos/lista-produtos';
import { NovoProduto } from './components/novo-produto/novo-produto';
import { ListaNotas } from './components/lista-notas/lista-notas';
import { NovaNota } from './components/nova-nota/nova-nota';
import { DetalheNota } from './components/detalhe-nota/detalhe-nota';

export const routes: Routes = [
  { path: 'produtos', component: ListaProdutos },
  { path: 'produtos/novo', component: NovoProduto },
  { path: 'notas', component: ListaNotas },
  { path: 'notas/nova', component: NovaNota },
  { path: 'notas/:id', component: DetalheNota },
  { path: '', redirectTo: '/produtos', pathMatch: 'full' }
];