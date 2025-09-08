import { RouterModule, Routes } from '@angular/router';
import { RegiaoComponent } from './regiao.component';
import { NgModule } from '@angular/core';

const routes: Routes = [
  { 
    path: '',
    component: RegiaoComponent
  },
];

@NgModule({
  imports: [RouterModule.forChild(routes)],
  exports: [RouterModule]
})

export class RegiaoRoutingModule {}