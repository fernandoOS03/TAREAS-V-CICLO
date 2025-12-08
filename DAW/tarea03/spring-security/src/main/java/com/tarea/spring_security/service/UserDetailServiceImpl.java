package com.tarea.spring_security.service;

import com.tarea.spring_security.model.Usuario; // Tu entidad
import com.tarea.spring_security.repository.UserRepository;
import org.springframework.beans.factory.annotation.Autowired;
import org.springframework.security.core.userdetails.User; // El de Spring Security
import org.springframework.security.core.userdetails.UserDetails;
import org.springframework.security.core.userdetails.UserDetailsService;
import org.springframework.security.core.userdetails.UsernameNotFoundException;
import org.springframework.stereotype.Service;

@Service
public class UserDetailServiceImpl implements UserDetailsService { // <--- FALTABA IMPLEMENTS
	
	@Autowired
	private UserRepository userRepository;
	
	@Override
	public UserDetails loadUserByUsername(String username) throws UsernameNotFoundException {
		// 1. Buscamos mi entidad '
		Usuario usuario = userRepository.findByUserName(username)
				.orElseThrow(() -> new UsernameNotFoundException("Usuario no encontrado " + username));
		
		// 2. Lo convertimos al 'User' de Spring Security
		return User.builder()
				.username(usuario.getUserName())
				.password(usuario.getPassword())
				.roles(usuario.getRole())
				.build();
	}
}