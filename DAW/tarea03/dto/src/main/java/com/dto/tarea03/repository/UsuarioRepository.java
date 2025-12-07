package com.dto.tarea03.repository;


import org.springframework.data.jpa.repository.JpaRepository;

import com.dto.tarea03.models.Usuario;

public interface UsuarioRepository extends JpaRepository<Usuario, Integer> {
	//Jpa ya me incluye el metodo "findByid" eso de manera nativa
}
