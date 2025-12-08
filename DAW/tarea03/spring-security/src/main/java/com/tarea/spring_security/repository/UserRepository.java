package com.tarea.spring_security.repository;

import java.util.Optional;

import org.springframework.data.jpa.repository.JpaRepository;

import com.tarea.spring_security.model.Usuario;
import java.util.List;


public interface UserRepository extends JpaRepository<Usuario, Long> {
	
	Optional<Usuario> findByUserName(String userName); 

}
